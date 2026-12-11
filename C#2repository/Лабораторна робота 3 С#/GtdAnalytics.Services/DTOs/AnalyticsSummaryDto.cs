using System.Collections.Generic;

namespace GtdAnalytics.Services.DTOs
{
    public class CountryStatDto
    {
        public string Country { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public int IncidentsCount { get; set; }
        public int TotalKilled { get; set; }
        public int TotalWounded { get; set; }
    }

    public class GroupStatDto
    {
        public string GroupName { get; set; } = string.Empty;
        public int IncidentsCount { get; set; }
        public int TotalKilled { get; set; }
        public int TotalWounded { get; set; }
        public string TopTargetType { get; set; } = string.Empty;
    }

    public class YearStatDto
    {
        public int Year { get; set; }
        public int IncidentsCount { get; set; }
        public int ExtendedCount { get; set; }
        public double ExtendedPercent { get; set; }
        public int TotalKilled { get; set; }
        public int TotalWounded { get; set; }
    }

    public class UnresolvedIncidentDto
    {
        public long EventId { get; set; }
        public string DateText { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string AttackType { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public int Killed { get; set; }
        public int Wounded { get; set; }
    }

    public class AnalyticsReportResult
    {
        public object DataSource { get; set; } = new List<object>();
        public int TotalIncidents { get; set; }
        public int TotalKilled { get; set; }
        public int TotalWounded { get; set; }
    }
}