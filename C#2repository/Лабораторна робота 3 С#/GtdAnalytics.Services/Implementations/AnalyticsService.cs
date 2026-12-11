using GtdAnalytics.Data.Migration;
using GtdAnalytics.Services.DTOs;
using GtdAnalytics.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace GtdAnalytics.Services.Implementations
{
    public class AnalyticsService : IAnalyticsService
    {
        public AnalyticsReportResult GetTop10CountriesReport()
        {
            using var context = new GtdDbContext();
            var raw = context.Incidents
                .AsNoTracking()
                .Include(i => i.Country)
                    .ThenInclude(c => c!.Region)
                .ToList();

            var top10 = raw
                .GroupBy(i => new
                {
                    Country = i.Country?.Name ?? "Невідомо",
                    Region = i.Country?.Region?.Name ?? "Невідомо"
                })
                .Select(g => new CountryStatDto
                {
                    Country = g.Key.Country,
                    Region = g.Key.Region,
                    IncidentsCount = g.Count(),
                    TotalKilled = g.Sum(x => x.KilledCount ?? 0),
                    TotalWounded = g.Sum(x => x.WoundedCount ?? 0)
                })
                .OrderByDescending(x => x.IncidentsCount)
                .Take(10)
                .ToList();

            return new AnalyticsReportResult
            {
                DataSource = top10,
                TotalIncidents = top10.Sum(x => x.IncidentsCount),
                TotalKilled = top10.Sum(x => x.TotalKilled),
                TotalWounded = top10.Sum(x => x.TotalWounded)
            };
        }

        public AnalyticsReportResult GetGroupActivityReport()
        {
            using var context = new GtdDbContext();
            var raw = context.Incidents
                .AsNoTracking()
                .Include(i => i.Group)
                .Include(i => i.TargetType)
                .ToList();

            var stats = raw
                .Where(i => i.Group != null && i.Group.Name != "Unknown")
                .GroupBy(i => i.Group!.Name)
                .Select(g => new GroupStatDto
                {
                    GroupName = g.Key,
                    IncidentsCount = g.Count(),
                    TotalKilled = g.Sum(x => x.KilledCount ?? 0),
                    TotalWounded = g.Sum(x => x.WoundedCount ?? 0),
                    TopTargetType = g.GroupBy(x => x.TargetType?.Name ?? "Інше")
                                     .OrderByDescending(tg => tg.Count())
                                     .Select(tg => tg.Key)
                                     .FirstOrDefault() ?? "-"
                })
                .OrderByDescending(x => x.IncidentsCount)
                .Take(20)
                .ToList();

            return new AnalyticsReportResult
            {
                DataSource = stats,
                TotalIncidents = stats.Sum(x => x.IncidentsCount),
                TotalKilled = stats.Sum(x => x.TotalKilled),
                TotalWounded = stats.Sum(x => x.TotalWounded)
            };
        }

        public AnalyticsReportResult GetYearlyDynamicsReport()
        {
            using var context = new GtdDbContext();
            var raw = context.Incidents
                .AsNoTracking()
                .ToList();

            var yearly = raw
                .GroupBy(i => i.Year)
                .Select(g =>
                {
                    int total = g.Count();
                    int ext = g.Count(x => x.IsExtended);
                    return new YearStatDto
                    {
                        Year = g.Key,
                        IncidentsCount = total,
                        ExtendedCount = ext,
                        ExtendedPercent = total > 0 ? Math.Round((double)ext / total * 100, 1) : 0,
                        TotalKilled = g.Sum(x => x.KilledCount ?? 0),
                        TotalWounded = g.Sum(x => x.WoundedCount ?? 0)
                    };
                })
                .OrderBy(x => x.Year)
                .ToList();

            return new AnalyticsReportResult
            {
                DataSource = yearly,
                TotalIncidents = yearly.Sum(x => x.IncidentsCount),
                TotalKilled = yearly.Sum(x => x.TotalKilled),
                TotalWounded = yearly.Sum(x => x.TotalWounded)
            };
        }

        public AnalyticsReportResult GetUnresolvedExtendedIncidentsReport()
        {
            using var context = new GtdDbContext();
            var list = context.Incidents
                .AsNoTracking()
                .Include(i => i.Country)
                .Include(i => i.AttackType)
                .Include(i => i.Group)
                .Where(i => i.IsExtended && i.ResolutionDate == null)
                .OrderByDescending(i => i.EventId)
                .Select(i => new UnresolvedIncidentDto
                {
                    EventId = i.EventId,
                    DateText = $"{i.Year:D4}-{i.Month:D2}-{i.Day:D2}",
                    Country = i.Country != null ? i.Country.Name : "-",
                    AttackType = i.AttackType != null ? i.AttackType.Name : "-",
                    GroupName = i.Group != null ? i.Group.Name : "Unknown",
                    Killed = i.KilledCount ?? 0,
                    Wounded = i.WoundedCount ?? 0
                })
                .ToList();

            return new AnalyticsReportResult
            {
                DataSource = list,
                TotalIncidents = list.Count,
                TotalKilled = list.Sum(x => x.Killed),
                TotalWounded = list.Sum(x => x.Wounded)
            };
        }
    }
}