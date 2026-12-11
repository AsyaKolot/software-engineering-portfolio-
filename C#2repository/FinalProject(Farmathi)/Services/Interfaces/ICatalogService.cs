using Services.DTOs;

namespace Services.Interfaces;

public interface ICatalogService
{
    Task<List<LookupItemDto>> GetPharmaciesAsync();
    Task<List<LookupItemDto>> GetPharmacistsAsync(int pharmacyId);
    Task<List<LookupItemDto>> GetSuppliersAsync();
    Task<List<LookupItemDto>> GetManufacturersAsync();
    Task<List<ProductSearchDto>> SearchCatalogAsync(int pharmacyId, string? query);
    Task<List<AnalogItemDto>> GetAnalogsAsync(int pharmacyId, int medicationId);
    Task<List<BranchStockDto>> GetNetworkStockAsync(int? medicationId, int? productId);
    Task SaveMedicationAsync(SaveMedicationDto dto);
    Task DeleteMedicationAsync(int medicationId);
}