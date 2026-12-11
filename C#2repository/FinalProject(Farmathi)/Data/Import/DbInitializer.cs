using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;

namespace Data.Import;

public static class DbInitializer
{
    public static async Task SeedAsync(PharmacyDbContext context, string seedFolderPath)
    {
        await context.Database.MigrateAsync();

        if (await context.Pharmacies.AnyAsync())
            return;

        if (!Directory.Exists(seedFolderPath))
            throw new DirectoryNotFoundException($"Папку з даними не знайдено: {seedFolderPath}");

        await ImportCsvAsync<Status>(context, Path.Combine(seedFolderPath, "Status.csv"));
        await ImportCsvAsync<Discount>(context, Path.Combine(seedFolderPath, "Discounts.csv"));
        await ImportCsvAsync<Manufacturer>(context, Path.Combine(seedFolderPath, "Manufacturers.csv"));
        await ImportCsvAsync<ActiveSubstance>(context, Path.Combine(seedFolderPath, "Active_Substances.csv"));
        await ImportCsvAsync<Pharmacy>(context, Path.Combine(seedFolderPath, "Pharmacies.csv"));
        await ImportCsvAsync<Supplier>(context, Path.Combine(seedFolderPath, "Suppliers.csv"));
        await context.SaveChangesAsync();

        await ImportCsvAsync<Customer>(context, Path.Combine(seedFolderPath, "Customers.csv"));
        await ImportCsvAsync<Pharmacist>(context, Path.Combine(seedFolderPath, "Pharmacists.csv"));
        await ImportCsvAsync<Medication>(context, Path.Combine(seedFolderPath, "Medications.csv"));
        await ImportCsvAsync<MedicalProduct>(context, Path.Combine(seedFolderPath, "Medical_Products.csv"));
        await context.SaveChangesAsync();

        await ImportCsvAsync<DrugComposition>(context, Path.Combine(seedFolderPath, "Drug_Composition.csv"));
        await ImportCsvAsync<MedicalDevice>(context, Path.Combine(seedFolderPath, "Medical_Devices.csv"));
        await ImportCsvAsync<MedicalEquipment>(context, Path.Combine(seedFolderPath, "Medical_Equipment.csv"));
        await ImportCsvAsync<Parapharmaceutical>(context, Path.Combine(seedFolderPath, "Parapharmaceuticals.csv"));
        await context.SaveChangesAsync();

        await ImportCsvAsync<PharmacyStock>(context, Path.Combine(seedFolderPath, "Pharmacy_Stock.csv"));
        await ImportCsvAsync<Supply>(context, Path.Combine(seedFolderPath, "Supplies.csv"));
        await ImportCsvAsync<Reservation>(context, Path.Combine(seedFolderPath, "Reservations.csv"));
        await ImportCsvAsync<Order>(context, Path.Combine(seedFolderPath, "Orders.csv"));
        await context.SaveChangesAsync();
    }

    private static async Task ImportCsvAsync<T>(PharmacyDbContext context, string filePath) where T : class, new()
    {
        if (!File.Exists(filePath))
            return;

        var records = new List<T>();
        var properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .ToDictionary(p => p.Name.Replace("_", "").ToLowerInvariant(), p => p);

        using var parser = new TextFieldParser(filePath)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");

        if (parser.EndOfData)
            return;

        var headers = parser.ReadFields();
        if (headers == null)
            return;

        var normalizedHeaders = headers
            .Select(h => h.Trim().Replace("_", "").ToLowerInvariant())
            .ToArray();

        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields();
            if (fields == null)
                continue;

            var entity = new T();
            for (int i = 0; i < normalizedHeaders.Length && i < fields.Length; i++)
            {
                if (!properties.TryGetValue(normalizedHeaders[i], out var prop))
                    continue;

                var rawValue = fields[i]?.Trim();
                var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                if (string.IsNullOrEmpty(rawValue))
                {
                    if (Nullable.GetUnderlyingType(prop.PropertyType) != null || !prop.PropertyType.IsValueType)
                        prop.SetValue(entity, null);
                    continue;
                }

                object? convertedValue;
                if (targetType == typeof(bool))
                {
                    convertedValue = rawValue is "1" or "true" or "True" or "TRUE" or "так" or "Так";
                }
                else if (targetType == typeof(DateTime))
                {
                    convertedValue = DateTime.Parse(rawValue, CultureInfo.InvariantCulture);
                }
                else
                {
                    var converter = TypeDescriptor.GetConverter(targetType);
                    convertedValue = converter.ConvertFromString(null, CultureInfo.InvariantCulture, rawValue);
                }

                prop.SetValue(entity, convertedValue);
            }

            records.Add(entity);
        }

        if (records.Count > 0)
            await context.Set<T>().AddRangeAsync(records);
    }
}