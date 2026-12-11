using Data.Entities;
using Data.Validator;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations;

public class SupplyService : ISupplyService
{
    private readonly IStockRepository _stockRepo;
    private readonly ISupplyRepository _supplyRepo;
    private readonly IUnitOfWork _uow;

    public SupplyService(
        IStockRepository stockRepo,
        ISupplyRepository supplyRepo,
        IUnitOfWork uow)
    {
        _stockRepo = stockRepo;
        _supplyRepo = supplyRepo;
        _uow = uow;
    }

    public async Task<List<SupplyListItemDto>> GetRecentSuppliesAsync(int pharmacyId)
    {
        var list = await _supplyRepo.GetRecentSuppliesAsync(pharmacyId);
        return list.Select(s => new SupplyListItemDto
        {
            SupplyId = s.SupplyId,
            TtnNumber = s.TtnNumber,
            SupplyDate = s.SupplyDate,
            SupplierName = s.Supplier?.CompanyName ?? "Невідомо",
            ItemName = s.Medication?.TradeName ?? s.Product?.ProductName ?? "Товар",
            QuantityReceived = s.QuantityReceived,
            TotalAmount = s.TotalAmount
        }).ToList();
    }

    public async Task RegisterSupplyAsync(CreateSupplyDto request)
    {
        if (await _supplyRepo.SupplyTtnExistsAsync(request.TtnNumber))
            throw new InvalidOperationException($"Поставка з номером ТТН '{request.TtnNumber}' вже зареєстрована.");

        var supply = new Supply
        {
            PharmacyId = request.PharmacyId,
            SupplierId = request.SupplierId,
            PharmacistId = request.PharmacistId,
            MedicationId = request.MedicationId,
            ProductId = request.ProductId,
            TtnNumber = request.TtnNumber.Trim(),
            SupplyDate = DateTime.Now,
            QuantityReceived = request.QuantityReceived,
            PurchasePrice = request.PurchasePrice,
            RetailPrice = request.RetailPrice,
            TotalAmount = Math.Round(request.PurchasePrice * request.QuantityReceived, 2)
        };
        EntityValidator.ValidateSupply(supply);

        await _uow.BeginTransactionAsync();
        try
        {
            await _supplyRepo.AddSupplyAsync(supply);

            var stock = await _stockRepo.GetStockItemAsync(request.PharmacyId, request.MedicationId, request.ProductId);
            if (stock != null)
            {
                stock.Quantity += request.QuantityReceived;
            }
            else
            {
                await _stockRepo.AddStockAsync(new PharmacyStock
                {
                    PharmacyId = request.PharmacyId,
                    MedicationId = request.MedicationId,
                    ProductId = request.ProductId,
                    Quantity = request.QuantityReceived
                });
            }

            await _uow.SaveChangesAsync();
            await _uow.CommitTransactionAsync();
        }
        catch
        {
            await _uow.RollbackTransactionAsync();
            throw;
        }
    }
}