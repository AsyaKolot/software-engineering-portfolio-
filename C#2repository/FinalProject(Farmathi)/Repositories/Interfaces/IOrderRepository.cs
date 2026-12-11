using Data.Entities;

namespace Repositories.Interfaces;

public interface IOrderRepository
{
    Task AddOrderAsync(Order order);
    Task<Order?> GetOrderByIdAsync(int orderId);
    Task<List<Order>> GetOrdersByPharmacyAsync(int pharmacyId);
    Task<List<Order>> GetOrdersByPeriodAsync(int pharmacyId, DateTime from, DateTime to);
    void DeleteOrder(Order order);
}