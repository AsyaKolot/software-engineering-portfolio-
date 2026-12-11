using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class MedicationRepository : IMedicationRepository
{
    private readonly PharmacyDbContext _context;
    public MedicationRepository(PharmacyDbContext context) => _context = context;

    public Task<List<Medication>> SearchMedicationsAsync(string? query)
    {
        var q = _context.Medications.Include(m => m.Manufacturer).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(m => EF.Functions.Like(m.TradeName, $"%{query.Trim()}%"));
        return q.OrderBy(m => m.TradeName).ToListAsync();
    }

    public Task<List<MedicalProduct>> SearchMedicalProductsAsync(string? query)
    {
        var q = _context.MedicalProducts.Include(p => p.Manufacturer).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(p => EF.Functions.Like(p.ProductName, $"%{query.Trim()}%"));
        return q.OrderBy(p => p.ProductName).ToListAsync();
    }

    public async Task<List<Medication>> GetAnalogsByMedicationIdAsync(int medicationId)
    {
        var target = await _context.Medications.FindAsync(medicationId);
        if (target == null) return new List<Medication>();

        var substanceIds = await _context.DrugCompositions
            .Where(dc => dc.DrugId == target.DrugId)
            .Select(dc => dc.SubstanceId)
            .ToListAsync();

        if (substanceIds.Count == 0) return new List<Medication>();

        var analogDrugIds = await _context.DrugCompositions
            .Where(dc => substanceIds.Contains(dc.SubstanceId) && dc.DrugId != target.DrugId)
            .Select(dc => dc.DrugId)
            .Distinct()
            .ToListAsync();

        return await _context.Medications
            .Include(m => m.Manufacturer)
            .Where(m => analogDrugIds.Contains(m.DrugId))
            .OrderBy(m => m.Price)
            .ToListAsync();
    }

    public Task<Medication?> GetMedicationByIdAsync(int medicationId) =>
        _context.Medications.Include(m => m.Manufacturer).FirstOrDefaultAsync(m => m.MedicationId == medicationId);

    public Task<List<Manufacturer>> GetAllManufacturersAsync() =>
        _context.Manufacturers.OrderBy(m => m.Name).ToListAsync();

    public async Task AddMedicationAsync(Medication medication)
    {
        if (medication.DrugId == 0)
        {
            var firstDrug = await _context.DrugCompositions.Select(d => d.DrugId).FirstOrDefaultAsync();
            medication.DrugId = firstDrug > 0 ? firstDrug : 1;
        }
        await _context.Medications.AddAsync(medication);
    }

    public async Task DeleteMedicationAsync(int medicationId)
    {
        var med = await _context.Medications.FindAsync(medicationId);
        if (med != null)
            _context.Medications.Remove(med);
    }
}