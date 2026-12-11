using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class SupplyRepository : ISupplyRepository
{
    private readonly PharmacyDbContext _context;
    public SupplyRepository(PharmacyDbContext context) => _context = context;

    public Task<List<Pharmacist>> GetPharmacistsByPharmacyAsync(int pharmacyId) =>
        _context.Pharmacists.Where(p => p.PharmacyId == pharmacyId).ToListAsync();

    public Task<List<Supplier>> GetAllSuppliersAsync() =>
        _context.Suppliers.OrderBy(s => s.CompanyName).ToListAsync();

    public Task<bool> SupplyTtnExistsAsync(string ttnNumber) =>
        _context.Supplies.AnyAsync(s => s.TtnNumber == ttnNumber.Trim());

    public async Task AddSupplyAsync(Supply supply) =>
        await _context.Supplies.AddAsync(supply);

    public Task<List<Supply>> GetRecentSuppliesAsync(int pharmacyId)
    {
        return _context.Supplies
            .Include(s => s.Supplier)
            .Include(s => s.Medication)
            .Include(s => s.Product)
            .Where(s => s.PharmacyId == pharmacyId)
            .OrderByDescending(s => s.SupplyDate)
            .Take(50)
            .ToListAsync();
    }
}