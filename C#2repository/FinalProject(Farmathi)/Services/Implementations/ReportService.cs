using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations;

public class ReportService : IReportService
{
    private readonly IStockRepository _stockRepo;
    private readonly IOrderRepository _orderRepo;

    public ReportService(IStockRepository stockRepo, IOrderRepository orderRepo)
    {
        _stockRepo = stockRepo;
        _orderRepo = orderRepo;
    }

    public async Task<RevenueReportDto> GetPharmacyReportAsync(int pharmacyId, DateTime from, DateTime to, int lowStockThreshold = 5)
    {
        var orders = await _orderRepo.GetOrdersByPeriodAsync(pharmacyId, from.Date, to.Date.AddDays(1).AddTicks(-1));
        var lowStock = await _stockRepo.GetLowStockItemsAsync(pharmacyId, lowStockThreshold);

        return new RevenueReportDto
        {
            OrdersCount = orders.Count,
            TotalUnitsSold = orders.Sum(o => o.Quantity),
            TotalRevenue = orders.Sum(o => o.TotalSum),
            LowStockItems = lowStock.Select(s => new LowStockItemDto
            {
                ItemName = s.Medication?.TradeName ?? s.Product?.ProductName ?? "Невідомий товар",
                Category = s.MedicationId.HasValue ? "Лікарський засіб" : "Медвиріб",
                Quantity = s.Quantity
            }).ToList()
        };
    }
}