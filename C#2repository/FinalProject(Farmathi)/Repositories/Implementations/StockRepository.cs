using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class StockRepository : IStockRepository
{
    private readonly PharmacyDbContext _context;
    public StockRepository(PharmacyDbContext context) => _context = context;

    public Task<List<Pharmacy>> GetAllPharmaciesAsync() =>
        _context.Pharmacies.OrderBy(p => p.Title).ToListAsync();

    public Task<List<PharmacyStock>> GetStockAcrossNetworkAsync(int? medicationId, int? productId)
    {
        return _context.PharmacyStocks
            .Include(s => s.Pharmacy)
            .Where(s => s.MedicationId == medicationId && s.ProductId == productId)
            .OrderByDescending(s => s.Quantity)
            .ToListAsync();
    }

    public Task<PharmacyStock?> GetStockItemAsync(int pharmacyId, int? medicationId, int? productId)
    {
        return _context.PharmacyStocks
            .FirstOrDefaultAsync(s => s.PharmacyId == pharmacyId
                                   && s.MedicationId == medicationId
                                   && s.ProductId == productId);
    }

    public async Task AddStockAsync(PharmacyStock stock) =>
        await _context.PharmacyStocks.AddAsync(stock);

    public Task<List<PharmacyStock>> GetLowStockItemsAsync(int pharmacyId, int threshold)
    {
        return _context.PharmacyStocks
            .Include(s => s.Medication)
            .Include(s => s.Product)
            .Where(s => s.PharmacyId == pharmacyId && s.Quantity <= threshold)
            .OrderBy(s => s.Quantity)
            .ToListAsync();
    }
}