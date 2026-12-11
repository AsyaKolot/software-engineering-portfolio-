using GtdAnalytics.Data.Entities;
using System.Collections.Generic;

namespace GtdAnalytics.Data.Entities
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int RegionId { get; set; }
        public Region? Region { get; set; }

        public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    }
}