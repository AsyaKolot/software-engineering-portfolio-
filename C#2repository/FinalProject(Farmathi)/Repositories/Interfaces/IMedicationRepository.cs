using Data.Entities;

namespace Repositories.Interfaces;

public interface IMedicationRepository
{
    Task<List<Medication>> SearchMedicationsAsync(string? query);
    Task<List<MedicalProduct>> SearchMedicalProductsAsync(string? query);
    Task<List<Medication>> GetAnalogsByMedicationIdAsync(int medicationId);
    Task<Medication?> GetMedicationByIdAsync(int medicationId);
    Task<List<Manufacturer>> GetAllManufacturersAsync();
    Task AddMedicationAsync(Medication medication);
    Task DeleteMedicationAsync(int medicationId);
}