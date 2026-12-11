using System;

namespace GtdAnalytics.Data.Entities
{
    public class Incident
    {
        public long EventId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public string? ApproxDate { get; set; }
        public bool IsExtended { get; set; }
        public DateTime? ResolutionDate { get; set; }
        public int? KilledCount { get; set; }
        public int? WoundedCount { get; set; }

        public int CountryId { get; set; }
        public int AttackTypeId { get; set; }
        public int TargetTypeId { get; set; }
        public int GroupId { get; set; }

        public Country? Country { get; set; }
        public AttackType? AttackType { get; set; }
        public TargetType? TargetType { get; set; }
        public PerpetratorGroup? Group { get; set; }
    }
}