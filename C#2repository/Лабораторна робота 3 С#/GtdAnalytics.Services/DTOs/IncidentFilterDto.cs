namespace GtdAnalytics.Services.DTOs
{
    public class IncidentFilterDto
    {
        public int? CountryId { get; set; }
        public int? AttackTypeId { get; set; }
        public int? TargetTypeId { get; set; }
        public string? GroupNamePart { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        public bool? IsExtended { get; set; }
    }
}