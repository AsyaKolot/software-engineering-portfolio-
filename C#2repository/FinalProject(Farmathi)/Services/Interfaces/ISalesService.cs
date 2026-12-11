using Services.DTOs;

namespace Services.Interfaces;

public interface ISalesService
{
    Task<CustomerInfoDto?> FindCustomerAsync(string cardOrPhone);
    Task<SaleReceiptDto> ProcessSaleAsync(CreateSaleDto request);
    Task<List<OrderListItemDto>> GetPharmacyOrdersAsync(int pharmacyId);
    Task UpdateOrderQuantityAsync(int orderId, int newQuantity);
    Task DeleteOrderAsync(int orderId);
}