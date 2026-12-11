using GtdAnalytics.Data.Entities;
using GtdAnalytics.Data.Import;
using GtdAnalytics.Data.Migration;
using GtdAnalytics.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace GtdAnalytics.Services.Implementations
{
    public class CsvImportService : IImportService
    {
        public async Task<ImportResult> ImportFromCsvAsync(
            string filePath,
            int maxRows,
            bool clearBeforeImport,
            IProgress<int>? progress = null)
        {
            return await Task.Run(() =>
            {
                var result = new ImportResult();

                if (!File.Exists(filePath))
                    throw new FileNotFoundException("Обраний CSV-файл не знайдено.", filePath);

                using var context = new GtdDbContext();
                context.Database.Migrate();

                if (clearBeforeImport)
                {
                    result.Logs.Add("Очищення попередніх записів у базі даних...");
                    context.Incidents.ExecuteDelete();
                    context.Countries.ExecuteDelete();
                    context.Regions.ExecuteDelete();
                    context.AttackTypes.ExecuteDelete();
                    context.TargetTypes.ExecuteDelete();
                    context.PerpetratorGroups.ExecuteDelete();
                    result.Logs.Add("Базу даних успішно очищено.");
                }
                var knownRegions = context.Regions.Select(r => r.Id).ToHashSet();
                var knownCountries = context.Countries.Select(c => c.Id).ToHashSet();
                var knownAttackTypes = context.AttackTypes.Select(a => a.Id).ToHashSet();
                var knownTargetTypes = context.TargetTypes.Select(t => t.Id).ToHashSet();
                var knownGroups = context.PerpetratorGroups
                    .ToDictionary(g => g.Name.ToLower(), g => g);
                var knownEventIds = context.Incidents.Select(i => i.EventId).ToHashSet();

                using var parser = new TextFieldParser(filePath);
                parser.TextFieldType = FieldType.Delimited;
                parser.SetDelimiters(",");
                parser.HasFieldsEnclosedInQuotes = true;

                if (parser.EndOfData)
                    throw new InvalidOperationException("CSV-файл порожній.");

                string[] headers = parser.ReadFields()!;
                var colIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < headers.Length; i++)
                {
                    if (!colIndex.ContainsKey(headers[i]))
                        colIndex[headers[i]] = i;
                }

                string[] requiredCols = { "eventid", "iyear", "imonth", "iday", "country", "country_txt", "region", "region_txt", "attacktype1", "attacktype1_txt", "targtype1", "targtype1_txt", "gname" };
                foreach (var col in requiredCols)
                {
                    if (!colIndex.ContainsKey(col))
                        throw new InvalidOperationException($"У CSV-файлі відсутній обов'язковий стовпець '{col}'.");
                }

                var newRegions = new List<Region>();
                var newCountries = new List<Country>();
                var newAttackTypes = new List<AttackType>();
                var newTargetTypes = new List<TargetType>();
                var newGroups = new List<PerpetratorGroup>();
                var pendingIncidents = new List<(Incident Incident, string GroupKey)>();

                int rowsProcessed = 0;

                while (!parser.EndOfData && rowsProcessed < maxRows)
                {
                    string[]? fields;
                    try
                    {
                        fields = parser.ReadFields();
                    }
                    catch
                    {
                        continue;
                    }

                    if (fields == null || fields.Length < requiredCols.Length)
                        continue;

                    rowsProcessed++;
                    result.TotalRowsRead = rowsProcessed;

                    if (rowsProcessed % 100 == 0)
                    {
                        int pct = Math.Min(90, (int)((double)rowsProcessed / maxRows * 90));
                        progress?.Report(pct);
                    }

                    if (!long.TryParse(GetVal(fields, colIndex, "eventid"), out long eventId))
                        continue;

                    if (knownEventIds.Contains(eventId))
                    {
                        result.SkippedDuplicates++;
                        continue;
                    }

                    int year = ParseInt(GetVal(fields, colIndex, "iyear"), 1970);
                    int month = Math.Clamp(ParseInt(GetVal(fields, colIndex, "imonth"), 0), 0, 12);
                    int day = Math.Clamp(ParseInt(GetVal(fields, colIndex, "iday"), 0), 0, 31);
                    if (month == 0) day = 0;

                    string? approxDate = NullIfEmpty(GetVal(fields, colIndex, "approxdate"));
                    bool isExtended = ParseInt(GetVal(fields, colIndex, "extended"), 0) == 1;
                    DateTime? resolution = ParseDate(GetVal(fields, colIndex, "resolution"));
                    if (!isExtended) resolution = null;

                    int regionId = ParseInt(GetVal(fields, colIndex, "region"), 1);
                    string regionName = Fallback(GetVal(fields, colIndex, "region_txt"), $"Region {regionId}");

                    int countryId = ParseInt(GetVal(fields, colIndex, "country"), 1);
                    string countryName = Fallback(GetVal(fields, colIndex, "country_txt"), $"Country {countryId}");

                    int attackTypeId = ParseInt(GetVal(fields, colIndex, "attacktype1"), 1);
                    string attackTypeName = Fallback(GetVal(fields, colIndex, "attacktype1_txt"), $"Attack {attackTypeId}");

                    int targetTypeId = ParseInt(GetVal(fields, colIndex, "targtype1"), 1);
                    string targetTypeName = Fallback(GetVal(fields, colIndex, "targtype1_txt"), $"Target {targetTypeId}");

                    string groupName = Fallback(GetVal(fields, colIndex, "gname"), "Unknown");
                    string groupKey = groupName.ToLower();

                    int? killed = ParseNullableNonNegInt(GetVal(fields, colIndex, "nkill"));
                    int? wounded = ParseNullableNonNegInt(GetVal(fields, colIndex, "nwound"));

                    if (!knownRegions.Contains(regionId))
                    {
                        knownRegions.Add(regionId);
                        newRegions.Add(new Region { Id = regionId, Name = regionName });
                    }

                    if (!knownCountries.Contains(countryId))
                    {
                        knownCountries.Add(countryId);
                        newCountries.Add(new Country { Id = countryId, Name = countryName, RegionId = regionId });
                    }

                    if (!knownAttackTypes.Contains(attackTypeId))
                    {
                        knownAttackTypes.Add(attackTypeId);
                        newAttackTypes.Add(new AttackType { Id = attackTypeId, Name = attackTypeName });
                    }

                    if (!knownTargetTypes.Contains(targetTypeId))
                    {
                        knownTargetTypes.Add(targetTypeId);
                        newTargetTypes.Add(new TargetType { Id = targetTypeId, Name = targetTypeName });
                    }

                    if (!knownGroups.ContainsKey(groupKey))
                    {
                        var grp = new PerpetratorGroup { Name = groupName };
                        knownGroups[groupKey] = grp;
                        newGroups.Add(grp);
                    }

                    knownEventIds.Add(eventId);
                    var inc = new Incident
                    {
                        EventId = eventId,
                        Year = year,
                        Month = month,
                        Day = day,
                        ApproxDate = approxDate,
                        IsExtended = isExtended,
                        ResolutionDate = resolution,
                        CountryId = countryId,
                        AttackTypeId = attackTypeId,
                        TargetTypeId = targetTypeId,
                        KilledCount = killed,
                        WoundedCount = wounded
                    };
                    pendingIncidents.Add((inc, groupKey));
                }

                if (newRegions.Count > 0) context.Regions.AddRange(newRegions);
                if (newCountries.Count > 0) context.Countries.AddRange(newCountries);
                if (newAttackTypes.Count > 0) context.AttackTypes.AddRange(newAttackTypes);
                if (newTargetTypes.Count > 0) context.TargetTypes.AddRange(newTargetTypes);
                if (newGroups.Count > 0) context.PerpetratorGroups.AddRange(newGroups);
                context.SaveChanges();

                result.RegionsAdded = newRegions.Count;
                result.CountriesAdded = newCountries.Count;
                result.AttackTypesAdded = newAttackTypes.Count;
                result.TargetTypesAdded = newTargetTypes.Count;
                result.GroupsAdded = newGroups.Count;

                foreach (var item in pendingIncidents)
                {
                    item.Incident.GroupId = knownGroups[item.GroupKey].Id;
                }

                var incidentsToSave = pendingIncidents.Select(p => p.Incident).ToList();
                if (incidentsToSave.Count > 0)
                {
                    context.Incidents.AddRange(incidentsToSave);
                    context.SaveChanges();
                }

                result.IncidentsAdded = incidentsToSave.Count;
                progress?.Report(100);

                result.Logs.Add($"Прочитано рядків із CSV: {result.TotalRowsRead}");
                result.Logs.Add($"Додано макрорегіонів: {result.RegionsAdded}");
                result.Logs.Add($"Додано країн: {result.CountriesAdded}");
                result.Logs.Add($"Додано типів атак: {result.AttackTypesAdded}");
                result.Logs.Add($"Додано типів цілей: {result.TargetTypesAdded}");
                result.Logs.Add($"Додано угруповань: {result.GroupsAdded}");
                result.Logs.Add($"Збережено інцидентів у БД: {result.IncidentsAdded}");
                if (result.SkippedDuplicates > 0)
                    result.Logs.Add($"Пропущено дублікатів (вже є в БД): {result.SkippedDuplicates}");

                return result;
            });
        }

        private static string GetVal(string[] fields, Dictionary<string, int> idx, string col)
        {
            if (idx.TryGetValue(col, out int i) && i >= 0 && i < fields.Length)
                return fields[i].Trim();
            return string.Empty;
        }

        private static string? NullIfEmpty(string val) => string.IsNullOrWhiteSpace(val) ? null : val;
        private static string Fallback(string val, string def) => string.IsNullOrWhiteSpace(val) ? def : val;

        private static int ParseInt(string val, int def)
        {
            if (double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out double d))
                return (int)Math.Round(d);
            return def;
        }

        private static int? ParseNullableNonNegInt(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return null;
            if (double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out double d))
            {
                int res = (int)Math.Round(d);
                return res >= 0 ? res : null;
            }
            return null;
        }

        private static DateTime? ParseDate(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return null;
            if (DateTime.TryParse(val, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                return dt;
            return null;
        }
    }
}