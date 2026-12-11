using Services.DTOs;

namespace Services.Interfaces;

public interface IReportService
{
    Task<RevenueReportDto> GetPharmacyReportAsync(int pharmacyId, DateTime from, DateTime to, int lowStockThreshold = 5);
}