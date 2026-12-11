using GtdAnalytics.Data.Entities;
using GtdAnalytics.Data.Migration;
using GtdAnalytics.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace GtdAnalytics.Repositories.Implementations
{
    public class IncidentRepository : Repository<Incident>, IIncidentRepository
    {
        public IncidentRepository(GtdDbContext context) : base(context)
        {
        }

        public List<Incident> GetAllWithDetails()
        {
            return _context.Incidents
                .AsNoTracking()
                .Include(i => i.Country)
                    .ThenInclude(c => c!.Region)
                .Include(i => i.AttackType)
                .Include(i => i.TargetType)
                .Include(i => i.Group)
                .OrderByDescending(i => i.EventId)
                .ToList();
        }

        public List<Incident> SearchIncidents(
            int? countryId,
            int? attackTypeId,
            int? targetTypeId,
            string? groupNamePart,
            int? year,
            int? month,
            int? day,
            bool? isExtended)
        {
            var query = _context.Incidents
                .AsNoTracking()
                .Include(i => i.Country)
                    .ThenInclude(c => c!.Region)
                .Include(i => i.AttackType)
                .Include(i => i.TargetType)
                .Include(i => i.Group)
                .AsQueryable();

            if (countryId.HasValue && countryId.Value > 0)
                query = query.Where(i => i.CountryId == countryId.Value);

            if (attackTypeId.HasValue && attackTypeId.Value > 0)
                query = query.Where(i => i.AttackTypeId == attackTypeId.Value);

            if (targetTypeId.HasValue && targetTypeId.Value > 0)
                query = query.Where(i => i.TargetTypeId == targetTypeId.Value);

            if (!string.IsNullOrWhiteSpace(groupNamePart))
            {
                string term = groupNamePart.Trim().ToLower();
                query = query.Where(i => i.Group != null && i.Group.Name.ToLower().Contains(term));
            }

            if (year.HasValue && year.Value > 0)
                query = query.Where(i => i.Year == year.Value);

            if (month.HasValue && month.Value > 0)
                query = query.Where(i => i.Month == month.Value);

            if (day.HasValue && day.Value > 0)
                query = query.Where(i => i.Day == day.Value);

            if (isExtended.HasValue)
                query = query.Where(i => i.IsExtended == isExtended.Value);

            return query.OrderByDescending(i => i.EventId).ToList();
        }

        public List<Country> GetCountriesWithRegions()
        {
            return _context.Countries
                .AsNoTracking()
                .Include(c => c.Region)
                .OrderBy(c => c.Name)
                .ToList();
        }
    }
}