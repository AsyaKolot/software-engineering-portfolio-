using System.Collections.Generic;

namespace GtdAnalytics.Data.Import
{
    public class ImportResult
    {
        public int TotalRowsRead { get; set; }
        public int RegionsAdded { get; set; }
        public int CountriesAdded { get; set; }
        public int AttackTypesAdded { get; set; }
        public int TargetTypesAdded { get; set; }
        public int GroupsAdded { get; set; }
        public int IncidentsAdded { get; set; }
        public int SkippedDuplicates { get; set; }
        public List<string> Logs { get; set; } = new List<string>();
    }
}