using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class OrderRepository : IOrderRepository
{
    private readonly PharmacyDbContext _context;
    public OrderRepository(PharmacyDbContext context) => _context = context;

    public async Task AddOrderAsync(Order order) =>
        await _context.Orders.AddAsync(order);

    public Task<Order?> GetOrderByIdAsync(int orderId) =>
        _context.Orders
            .Include(o => o.Medication)
            .Include(o => o.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

    public Task<List<Order>> GetOrdersByPharmacyAsync(int pharmacyId) =>
        _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Medication)
            .Include(o => o.Product)
            .Where(o => o.PharmacyId == pharmacyId)
            .OrderByDescending(o => o.OrderDatetime)
            .ToListAsync();

    public Task<List<Order>> GetOrdersByPeriodAsync(int pharmacyId, DateTime from, DateTime to)
    {
        return _context.Orders
            .Include(o => o.Medication)
            .Include(o => o.Product)
            .Where(o => o.PharmacyId == pharmacyId && o.OrderDatetime >= from && o.OrderDatetime <= to)
            .OrderByDescending(o => o.OrderDatetime)
            .ToListAsync();
    }

    public void DeleteOrder(Order order) =>
        _context.Orders.Remove(order);
}