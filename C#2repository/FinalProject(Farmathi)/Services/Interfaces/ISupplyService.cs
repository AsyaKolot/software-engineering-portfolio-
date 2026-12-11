using Services.DTOs;

namespace Services.Interfaces;

public interface ISupplyService
{
    Task<List<SupplyListItemDto>> GetRecentSuppliesAsync(int pharmacyId);
    Task RegisterSupplyAsync(CreateSupplyDto request);
}