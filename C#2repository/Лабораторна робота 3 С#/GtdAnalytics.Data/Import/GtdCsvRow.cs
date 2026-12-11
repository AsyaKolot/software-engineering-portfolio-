namespace GtdAnalytics.Data.Import
{
    public class GtdCsvRow
    {
        public long EventId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public string? ApproxDate { get; set; }
        public bool IsExtended { get; set; }
        public DateTime? ResolutionDate { get; set; }

        public int CountryId { get; set; }
        public string CountryName { get; set; } = string.Empty;

        public int RegionId { get; set; }
        public string RegionName { get; set; } = string.Empty;

        public int AttackTypeId { get; set; }
        public string AttackTypeName { get; set; } = string.Empty;

        public int TargetTypeId { get; set; }
        public string TargetTypeName { get; set; } = string.Empty;

        public string GroupName { get; set; } = "Unknown";

        public int? KilledCount { get; set; }
        public int? WoundedCount { get; set; }
    }
}