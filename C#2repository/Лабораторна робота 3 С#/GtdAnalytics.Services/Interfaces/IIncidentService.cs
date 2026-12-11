using GtdAnalytics.Data.Entities;
using GtdAnalytics.Services.DTOs;
using System.Collections.Generic;

namespace GtdAnalytics.Services.Interfaces
{
    public interface IIncidentService
    {
        void EnsureDatabaseCreated();

       
        List<Incident> GetAllIncidents();
        List<Incident> SearchIncidents(IncidentFilterDto filter);
        void AddIncident(Incident incident, string groupName);
        void UpdateIncident(Incident incident, string groupName);
        void DeleteIncident(long eventId);

        


        List<Region> GetRegions();
        void AddRegion(string name);
        void UpdateRegion(int id, string name);
        void DeleteRegion(int id);

        List<Country> GetCountries();
        void AddCountry(string name, int regionId);
        void UpdateCountry(int id, string name, int regionId);
        void DeleteCountry(int id);

        List<AttackType> GetAttackTypes();
        void AddAttackType(string name);
        void UpdateAttackType(int id, string name);
        void DeleteAttackType(int id);

        List<TargetType> GetTargetTypes();
        void AddTargetType(string name);
        void UpdateTargetType(int id, string name);
        void DeleteTargetType(int id);

        List<PerpetratorGroup> GetGroups();
        void AddGroup(string name);
        void UpdateGroup(int id, string name);
        void DeleteGroup(int id);
    }
}