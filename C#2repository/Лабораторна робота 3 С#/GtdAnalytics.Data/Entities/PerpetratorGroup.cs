using GtdAnalytics.Data.Entities;
using System.Collections.Generic;

namespace GtdAnalytics.Data.Entities
{
    public class PerpetratorGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    }
}