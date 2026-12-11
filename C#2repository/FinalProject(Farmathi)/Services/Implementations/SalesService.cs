using Data.Entities;
using Data.Validator;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations;

public class SalesService : ISalesService
{
    private readonly IMedicationRepository _medicationRepo;
    private readonly IStockRepository _stockRepo;
    private readonly ICustomerRepository _customerRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly IUnitOfWork _uow;

    public SalesService(
        IMedicationRepository medicationRepo,
        IStockRepository stockRepo,
        ICustomerRepository customerRepo,
        IOrderRepository orderRepo,
        IUnitOfWork uow)
    {
        _medicationRepo = medicationRepo;
        _stockRepo = stockRepo;
        _customerRepo = customerRepo;
        _orderRepo = orderRepo;
        _uow = uow;
    }

    public async Task<CustomerInfoDto?> FindCustomerAsync(string cardOrPhone)
    {
        if (string.IsNullOrWhiteSpace(cardOrPhone)) return null;
        var customer = await _customerRepo.FindCustomerAsync(cardOrPhone);
        if (customer == null) return null;

        return new CustomerInfoDto
        {
            CustomerId = customer.CustomerId,
            CardNumber = customer.CardNumber,
            Phone = customer.Phone,
            AccumulatedAmount = customer.AccumulatedAmount,
            DiscountPercentage = customer.Discount?.DiscountPercentage ?? 0
        };
    }

    public async Task<SaleReceiptDto> ProcessSaleAsync(CreateSaleDto request)
    {
        if (request.Quantity <= 0)
            throw new InvalidOperationException("Кількість товару має бути більшою за 0.");

        if (request.MedicationId.HasValue == request.ProductId.HasValue)
            throw new InvalidOperationException("Оберіть один товар для продажу.");

        var stock = await _stockRepo.GetStockItemAsync(request.PharmacyId, request.MedicationId, request.ProductId);
        if (stock == null || stock.Quantity < request.Quantity)
            throw new InvalidOperationException($"Недостатньо товару на складі аптеки (доступно: {stock?.Quantity ?? 0} шт.).");

        decimal basePrice;
        string itemName;

        if (request.MedicationId.HasValue)
        {
            var med = (await _medicationRepo.SearchMedicationsAsync(null))
                .FirstOrDefault(m => m.MedicationId == request.MedicationId.Value)
                ?? throw new InvalidOperationException("Препарат не знайдено в каталозі.");
            basePrice = med.Price;
            itemName = med.TradeName;
        }
        else
        {
            var prod = (await _medicationRepo.SearchMedicalProductsAsync(null))
                .FirstOrDefault(p => p.ProductId == request.ProductId!.Value)
                ?? throw new InvalidOperationException("Медичний виріб не знайдено в каталозі.");
            basePrice = prod.Price;
            itemName = prod.ProductName;
        }

        Customer? customer = null;
        decimal discountPct = 0;
        if (request.CustomerId.HasValue)
        {
            customer = await _customerRepo.GetCustomerByIdAsync(request.CustomerId.Value);
            discountPct = customer?.Discount?.DiscountPercentage ?? 0;
        }

        var actualPrice = Math.Round(basePrice * (1 - discountPct / 100m), 2);
        var totalSum = Math.Round(actualPrice * request.Quantity, 2);

        await _uow.BeginTransactionAsync();
        try
        {
            stock.Quantity -= request.Quantity;

            var order = new Order
            {
                PharmacyId = request.PharmacyId,
                CustomerId = request.CustomerId,
                MedicationId = request.MedicationId,
                ProductId = request.ProductId,
                ActualPrice = actualPrice,
                Quantity = request.Quantity,
                OrderDatetime = DateTime.Now,
                TotalSum = totalSum
            };
            EntityValidator.ValidateOrder(order);
            await _orderRepo.AddOrderAsync(order);

            if (customer != null)
            {
                customer.AccumulatedAmount += totalSum;
                var discounts = await _customerRepo.GetAllDiscountsAsync();
                var eligibleDiscount = discounts.FirstOrDefault(d => customer.AccumulatedAmount >= d.MinAmount);
                if (eligibleDiscount != null)
                    customer.DiscountId = eligibleDiscount.DiscountId;
            }

            await _uow.SaveChangesAsync();
            await _uow.CommitTransactionAsync();

            return new SaleReceiptDto
            {
                OrderId = order.OrderId,
                ItemName = itemName,
                Quantity = request.Quantity,
                BasePrice = basePrice,
                DiscountPercentage = discountPct,
                FinalPricePerUnit = actualPrice,
                TotalSum = totalSum,
                RemainingStock = stock.Quantity
            };
        }
        catch
        {
            await _uow.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<List<OrderListItemDto>> GetPharmacyOrdersAsync(int pharmacyId)
    {
        var orders = await _orderRepo.GetOrdersByPharmacyAsync(pharmacyId);
        return orders.Select(o => new OrderListItemDto
        {
            OrderId = o.OrderId,
            OrderDatetime = o.OrderDatetime,
            ItemName = o.Medication?.TradeName ?? o.Product?.ProductName ?? "Товар",
            CustomerInfo = o.Customer != null ? o.Customer.CardNumber : "Гість",
            Quantity = o.Quantity,
            ActualPrice = o.ActualPrice,
            TotalSum = o.TotalSum
        }).ToList();
    }

    public async Task UpdateOrderQuantityAsync(int orderId, int newQuantity)
    {
        if (newQuantity <= 0)
            throw new InvalidOperationException("Кількість має бути більшою за 0.");

        var order = await _orderRepo.GetOrderByIdAsync(orderId)
            ?? throw new InvalidOperationException("Замовлення не знайдено.");

        int diff = newQuantity - order.Quantity;
        var stock = await _stockRepo.GetStockItemAsync(order.PharmacyId, order.MedicationId, order.ProductId);

        if (diff > 0 && (stock == null || stock.Quantity < diff))
            throw new InvalidOperationException($"Недостатньо товару на складі для збільшення кількості (доступно ще: {stock?.Quantity ?? 0} шт.).");

        if (stock != null) stock.Quantity -= diff;
        order.Quantity = newQuantity;
        order.TotalSum = Math.Round(order.ActualPrice * newQuantity, 2);

        await _uow.SaveChangesAsync();
    }

    public async Task DeleteOrderAsync(int orderId)
    {
        var order = await _orderRepo.GetOrderByIdAsync(orderId)
            ?? throw new InvalidOperationException("Замовлення не знайдено.");

        var stock = await _stockRepo.GetStockItemAsync(order.PharmacyId, order.MedicationId, order.ProductId);
        if (stock != null) stock.Quantity += order.Quantity;

        _orderRepo.DeleteOrder(order);
        await _uow.SaveChangesAsync();
    }
}