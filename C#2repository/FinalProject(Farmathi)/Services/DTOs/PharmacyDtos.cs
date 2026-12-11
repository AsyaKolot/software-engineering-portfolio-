namespace Services.DTOs;

public record LookupItemDto(int Id, string Name);

public class ProductSearchDto
{
    public int? MedicationId { get; set; }
    public int? ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int ManufacturerId { get; set; }
    public string Manufacturer { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsPrescription { get; set; }
    public int CurrentPharmacyStock { get; set; }
}

public class SaveMedicationDto
{
    public int? MedicationId { get; set; }
    public string TradeName { get; set; } = string.Empty;
    public int ManufacturerId { get; set; }
    public decimal Price { get; set; }
    public bool IsPrescription { get; set; }
    public string StorageType { get; set; } = "Кімнатна температура";
}

public class AnalogItemDto
{
    public int MedicationId { get; set; }
    public string TradeName { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsPrescription { get; set; }
    public int CurrentPharmacyStock { get; set; }
}

public class BranchStockDto
{
    public int PharmacyId { get; set; }
    public string PharmacyTitle { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class CustomerInfoDto
{
    public int CustomerId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public decimal AccumulatedAmount { get; set; }
    public decimal DiscountPercentage { get; set; }
}

public class CreateSaleDto
{
    public int PharmacyId { get; set; }
    public int? CustomerId { get; set; }
    public int? MedicationId { get; set; }
    public int? ProductId { get; set; }
    public int Quantity { get; set; }
}

public class SaleReceiptDto
{
    public int OrderId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal BasePrice { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal FinalPricePerUnit { get; set; }
    public decimal TotalSum { get; set; }
    public int RemainingStock { get; set; }
}

public class OrderListItemDto
{
    public int OrderId { get; set; }
    public DateTime OrderDatetime { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string CustomerInfo { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal ActualPrice { get; set; }
    public decimal TotalSum { get; set; }
}

public class CreateReservationDto
{
    public int PharmacyId { get; set; }
    public int CustomerId { get; set; }
    public int? MedicationId { get; set; }
    public int? ProductId { get; set; }
    public int HoursValid { get; set; } = 24;
}

public class UpdateReservationDto
{
    public int ReservationId { get; set; }
    public int StatusId { get; set; }
    public DateTime ExpiryDatetime { get; set; }
}

public class ReservationListItemDto
{
    public int ReservationId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string CustomerInfo { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
}

public class CreateSupplyDto
{
    public int PharmacyId { get; set; }
    public int SupplierId { get; set; }
    public int PharmacistId { get; set; }
    public int? MedicationId { get; set; }
    public int? ProductId { get; set; }
    public string TtnNumber { get; set; } = string.Empty;
    public int QuantityReceived { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal RetailPrice { get; set; }
}

public class SupplyListItemDto
{
    public int SupplyId { get; set; }
    public string TtnNumber { get; set; } = string.Empty;
    public DateTime SupplyDate { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int QuantityReceived { get; set; }
    public decimal TotalAmount { get; set; }
}

public class LowStockItemDto
{
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class RevenueReportDto
{
    public int OrdersCount { get; set; }
    public int TotalUnitsSold { get; set; }
    public decimal TotalRevenue { get; set; }
    public List<LowStockItemDto> LowStockItems { get; set; } = new();
}