using GtdAnalytics.Data.Entities;
using GtdAnalytics.Data.Migration;
using GtdAnalytics.Data.Validator;
using GtdAnalytics.Repositories.Implementations;
using GtdAnalytics.Repositories.Interfaces;
using GtdAnalytics.Services.DTOs;
using GtdAnalytics.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GtdAnalytics.Services.Implementations
{
    public class IncidentService : IIncidentService
    {
        private readonly GtdDbContext _context;
        private readonly IIncidentRepository _incidentRepo;
        private readonly IRepository<Region> _regionRepo;
        private readonly IRepository<Country> _countryRepo;
        private readonly IRepository<AttackType> _attackTypeRepo;
        private readonly IRepository<TargetType> _targetTypeRepo;
        private readonly IRepository<PerpetratorGroup> _groupRepo;

        public IncidentService()
        {
            _context = new GtdDbContext();
            _incidentRepo = new IncidentRepository(_context);
            _regionRepo = new Repository<Region>(_context);
            _countryRepo = new Repository<Country>(_context);
            _attackTypeRepo = new Repository<AttackType>(_context);
            _targetTypeRepo = new Repository<TargetType>(_context);
            _groupRepo = new Repository<PerpetratorGroup>(_context);
        }

        public void EnsureDatabaseCreated()
        {
            _context.Database.Migrate();
        }

        public List<Incident> GetAllIncidents() => _incidentRepo.GetAllWithDetails();

        public List<Incident> SearchIncidents(IncidentFilterDto f)
        {
            return _incidentRepo.SearchIncidents(
                f.CountryId, f.AttackTypeId, f.TargetTypeId,
                f.GroupNamePart, f.Year, f.Month, f.Day, f.IsExtended);
        }

        public void AddIncident(Incident incident, string groupName)
        {
            incident.GroupId = ResolveOrCreateGroupId(groupName);
            incident.EventId = GenerateEventId(incident.Year, incident.Month, incident.Day);

            IncidentValidator.Validate(incident);
            _incidentRepo.Add(incident);
        }

        public void UpdateIncident(Incident incident, string groupName)
        {
            incident.GroupId = ResolveOrCreateGroupId(groupName);
            IncidentValidator.Validate(incident);
            _incidentRepo.Update(incident);
        }

        public void DeleteIncident(long eventId)
        {
            _incidentRepo.Delete(eventId);
        }

        private int ResolveOrCreateGroupId(string groupName)
        {
            string cleanName = string.IsNullOrWhiteSpace(groupName) ? "Unknown" : groupName.Trim();
            var existing = _context.PerpetratorGroups
                .AsNoTracking()
                .FirstOrDefault(g => g.Name.ToLower() == cleanName.ToLower());

            if (existing != null)
                return existing.Id;

            var newGroup = new PerpetratorGroup { Name = cleanName };
            _groupRepo.Add(newGroup);
            return newGroup.Id;
        }

        private long GenerateEventId(int year, int month, int day)
        {
            long datePrefix = (long)year * 100000000L + (long)month * 1000000L + (long)day * 10000L;
            long maxForDay = _context.Incidents
                .Where(i => i.EventId >= datePrefix && i.EventId < datePrefix + 10000)
                .Select(i => (long?)i.EventId)
                .Max() ?? datePrefix;

            return maxForDay + 1;
        }

        // --- Довідники (CRUD із захистом від порушення цілісності) ---
        public List<Region> GetRegions() => _regionRepo.GetAll().OrderBy(r => r.Name).ToList();
        public void AddRegion(string name)
        {
            ValidateDictName(name);
            int nextId = (_context.Regions.Select(r => (int?)r.Id).Max() ?? 0) + 1;
            _regionRepo.Add(new Region { Id = nextId, Name = name.Trim() });
        }
        public void UpdateRegion(int id, string name)
        {
            ValidateDictName(name);
            _regionRepo.Update(new Region { Id = id, Name = name.Trim() });
        }
        public void DeleteRegion(int id)
        {
            if (_context.Countries.Any(c => c.RegionId == id))
                throw new InvalidOperationException("Неможливо видалити регіон, оскільки до нього прив'язані країни (Restrict).");
            _regionRepo.Delete(id);
        }

        public List<Country> GetCountries() => _incidentRepo.GetCountriesWithRegions();
        public void AddCountry(string name, int regionId)
        {
            ValidateDictName(name);
            if (regionId <= 0) throw new InvalidOperationException("Оберіть макрорегіон для країни.");
            int nextId = (_context.Countries.Select(c => (int?)c.Id).Max() ?? 0) + 1;
            _countryRepo.Add(new Country { Id = nextId, Name = name.Trim(), RegionId = regionId });
        }
        public void UpdateCountry(int id, string name, int regionId)
        {
            ValidateDictName(name);
            if (regionId <= 0) throw new InvalidOperationException("Оберіть макрорегіон для країни.");
            _countryRepo.Update(new Country { Id = id, Name = name.Trim(), RegionId = regionId });
        }
        public void DeleteCountry(int id)
        {
            if (_context.Incidents.Any(i => i.CountryId == id))
                throw new InvalidOperationException("Неможливо видалити країну, оскільки вона використовується в інцидентах (Restrict).");
            _countryRepo.Delete(id);
        }

        public List<AttackType> GetAttackTypes() => _attackTypeRepo.GetAll().OrderBy(a => a.Name).ToList();
        public void AddAttackType(string name)
        {
            ValidateDictName(name);
            int nextId = (_context.AttackTypes.Select(a => (int?)a.Id).Max() ?? 0) + 1;
            _attackTypeRepo.Add(new AttackType { Id = nextId, Name = name.Trim() });
        }
        public void UpdateAttackType(int id, string name)
        {
            ValidateDictName(name);
            _attackTypeRepo.Update(new AttackType { Id = id, Name = name.Trim() });
        }
        public void DeleteAttackType(int id)
        {
            if (_context.Incidents.Any(i => i.AttackTypeId == id))
                throw new InvalidOperationException("Неможливо видалити тип атаки, оскільки він використовується в інцидентах (Restrict).");
            _attackTypeRepo.Delete(id);
        }

        public List<TargetType> GetTargetTypes() => _targetTypeRepo.GetAll().OrderBy(t => t.Name).ToList();
        public void AddTargetType(string name)
        {
            ValidateDictName(name);
            int nextId = (_context.TargetTypes.Select(t => (int?)t.Id).Max() ?? 0) + 1;
            _targetTypeRepo.Add(new TargetType { Id = nextId, Name = name.Trim() });
        }
        public void UpdateTargetType(int id, string name)
        {
            ValidateDictName(name);
            _targetTypeRepo.Update(new TargetType { Id = id, Name = name.Trim() });
        }
        public void DeleteTargetType(int id)
        {
            if (_context.Incidents.Any(i => i.TargetTypeId == id))
                throw new InvalidOperationException("Неможливо видалити тип цілі, оскільки він використовується в інцидентах (Restrict).");
            _targetTypeRepo.Delete(id);
        }

        public List<PerpetratorGroup> GetGroups() => _groupRepo.GetAll().OrderBy(g => g.Name).ToList();
        public void AddGroup(string name)
        {
            ValidateDictName(name);
            _groupRepo.Add(new PerpetratorGroup { Name = name.Trim() });
        }
        public void UpdateGroup(int id, string name)
        {
            ValidateDictName(name);
            _groupRepo.Update(new PerpetratorGroup { Id = id, Name = name.Trim() });
        }
        public void DeleteGroup(int id)
        {
            if (_context.Incidents.Any(i => i.GroupId == id))
                throw new InvalidOperationException("Неможливо видалити угруповання, оскільки воно прив'язане до інцидентів (Restrict).");
            _groupRepo.Delete(id);
        }

        private void ValidateDictName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("Назва запису довідника не може бути порожньою.");
        }
    }
}