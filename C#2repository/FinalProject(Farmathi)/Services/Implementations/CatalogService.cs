using Data.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations;

public class CatalogService : ICatalogService
{
    private readonly IMedicationRepository _medicationRepo;
    private readonly IStockRepository _stockRepo;
    private readonly ISupplyRepository _supplyRepo;
    private readonly IUnitOfWork _uow;

    public CatalogService(
        IMedicationRepository medicationRepo,
        IStockRepository stockRepo,
        ISupplyRepository supplyRepo,
        IUnitOfWork uow)
    {
        _medicationRepo = medicationRepo;
        _stockRepo = stockRepo;
        _supplyRepo = supplyRepo;
        _uow = uow;
    }

    public async Task<List<LookupItemDto>> GetPharmaciesAsync()
    {
        var list = await _stockRepo.GetAllPharmaciesAsync();
        return list.Select(p => new LookupItemDto(p.PharmacyId, $"{p.Title} ({p.Address})")).ToList();
    }

    public async Task<List<LookupItemDto>> GetPharmacistsAsync(int pharmacyId)
    {
        var list = await _supplyRepo.GetPharmacistsByPharmacyAsync(pharmacyId);
        return list.Select(p => new LookupItemDto(p.PharmacistId, $"Фармацевт #{p.PharmacistId} ({p.Qualification})")).ToList();
    }

    public async Task<List<LookupItemDto>> GetSuppliersAsync()
    {
        var list = await _supplyRepo.GetAllSuppliersAsync();
        return list.Select(s => new LookupItemDto(s.SupplierId, $"{s.CompanyName} (ЄДРПОУ: {s.Edrpou})")).ToList();
    }

    public async Task<List<LookupItemDto>> GetManufacturersAsync()
    {
        var list = await _medicationRepo.GetAllManufacturersAsync();
        return list.Select(m => new LookupItemDto(m.ManufacturerId, m.Name)).ToList();
    }

    public async Task<List<ProductSearchDto>> SearchCatalogAsync(int pharmacyId, string? query)
    {
        var meds = await _medicationRepo.SearchMedicationsAsync(query);
        var prods = await _medicationRepo.SearchMedicalProductsAsync(query);
        var result = new List<ProductSearchDto>();

        foreach (var m in meds)
        {
            var stock = await _stockRepo.GetStockItemAsync(pharmacyId, m.MedicationId, null);
            result.Add(new ProductSearchDto
            {
                MedicationId = m.MedicationId,
                Name = m.TradeName,
                Category = "Лікарський засіб",
                ManufacturerId = m.ManufacturerId,
                Manufacturer = m.Manufacturer?.Name ?? "Не вказано",
                Price = m.Price,
                IsPrescription = m.IsPrescription,
                CurrentPharmacyStock = stock?.Quantity ?? 0
            });
        }

        foreach (var p in prods)
        {
            var stock = await _stockRepo.GetStockItemAsync(pharmacyId, null, p.ProductId);
            result.Add(new ProductSearchDto
            {
                ProductId = p.ProductId,
                Name = p.ProductName,
                Category = "Медвиріб / Товар",
                ManufacturerId = p.ManufacturerId,
                Manufacturer = p.Manufacturer?.Name ?? "Не вказано",
                Price = p.Price,
                IsPrescription = false,
                CurrentPharmacyStock = stock?.Quantity ?? 0
            });
        }

        return result.OrderBy(x => x.Name).ToList();
    }

    public async Task<List<AnalogItemDto>> GetAnalogsAsync(int pharmacyId, int medicationId)
    {
        var analogs = await _medicationRepo.GetAnalogsByMedicationIdAsync(medicationId);
        var result = new List<AnalogItemDto>();

        foreach (var a in analogs)
        {
            var stock = await _stockRepo.GetStockItemAsync(pharmacyId, a.MedicationId, null);
            result.Add(new AnalogItemDto
            {
                MedicationId = a.MedicationId,
                TradeName = a.TradeName,
                Manufacturer = a.Manufacturer?.Name ?? "Не вказано",
                Price = a.Price,
                IsPrescription = a.IsPrescription,
                CurrentPharmacyStock = stock?.Quantity ?? 0
            });
        }

        return result;
    }

    public async Task<List<BranchStockDto>> GetNetworkStockAsync(int? medicationId, int? productId)
    {
        var stocks = await _stockRepo.GetStockAcrossNetworkAsync(medicationId, productId);
        return stocks.Select(s => new BranchStockDto
        {
            PharmacyId = s.PharmacyId,
            PharmacyTitle = s.Pharmacy?.Title ?? $"Аптека #{s.PharmacyId}",
            Address = s.Pharmacy?.Address ?? "",
            Phone = s.Pharmacy?.Phone ?? "",
            Quantity = s.Quantity
        }).ToList();
    }

    public async Task SaveMedicationAsync(SaveMedicationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TradeName))
            throw new InvalidOperationException("Введіть торгову назву препарату.");
        if (dto.Price <= 0)
            throw new InvalidOperationException("Ціна препарату має бути більшою за 0.");

        if (dto.MedicationId.HasValue)
        {
            var existing = await _medicationRepo.GetMedicationByIdAsync(dto.MedicationId.Value)
                ?? throw new InvalidOperationException("Препарат не знайдено.");
            existing.TradeName = dto.TradeName.Trim();
            existing.ManufacturerId = dto.ManufacturerId;
            existing.Price = dto.Price;
            existing.IsPrescription = dto.IsPrescription;
            existing.StorageType = dto.StorageType;
        }
        else
        {
            await _medicationRepo.AddMedicationAsync(new Medication
            {
                TradeName = dto.TradeName.Trim(),
                ManufacturerId = dto.ManufacturerId,
                Price = dto.Price,
                IsPrescription = dto.IsPrescription,
                StorageType = dto.StorageType
            });
        }

        await _uow.SaveChangesAsync();
    }

    public async Task DeleteMedicationAsync(int medicationId)
    {
        await _medicationRepo.DeleteMedicationAsync(medicationId);
        await _uow.SaveChangesAsync();
    }
}