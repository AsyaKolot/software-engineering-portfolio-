using GtdAnalytics.Data.Entities;
using System.Collections.Generic;

namespace GtdAnalytics.Repositories.Interfaces
{
    public interface IIncidentRepository : IRepository<Incident>
    {
        List<Incident> GetAllWithDetails();
        List<Incident> SearchIncidents(
            int? countryId,
            int? attackTypeId,
            int? targetTypeId,
            string? groupNamePart,
            int? year,
            int? month,
            int? day,
            bool? isExtended);
        List<Country> GetCountriesWithRegions();
    }
}