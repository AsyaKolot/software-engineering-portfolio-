using Data.Entities;

namespace Repositories.Interfaces;

public interface IStockRepository
{
    Task<List<Pharmacy>> GetAllPharmaciesAsync();
    Task<List<PharmacyStock>> GetStockAcrossNetworkAsync(int? medicationId, int? productId);
    Task<PharmacyStock?> GetStockItemAsync(int pharmacyId, int? medicationId, int? productId);
    Task AddStockAsync(PharmacyStock stock);
    Task<List<PharmacyStock>> GetLowStockItemsAsync(int pharmacyId, int threshold);
}