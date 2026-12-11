using Data.Entities;

namespace Repositories.Interfaces;

public interface ISupplyRepository
{
    Task<List<Pharmacist>> GetPharmacistsByPharmacyAsync(int pharmacyId);
    Task<List<Supplier>> GetAllSuppliersAsync();
    Task<bool> SupplyTtnExistsAsync(string ttnNumber);
    Task AddSupplyAsync(Supply supply);
    Task<List<Supply>> GetRecentSuppliesAsync(int pharmacyId);
}