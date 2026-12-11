using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Supply
{
    [Key]
    public int SupplyId { get; set; }
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public int PharmacistId { get; set; }
    public Pharmacist? Pharmacist { get; set; }
    public int PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    public int? MedicationId { get; set; }
    public Medication? Medication { get; set; }
    public int? ProductId { get; set; }
    public MedicalProduct? Product { get; set; }
    public string TtnNumber { get; set; } = string.Empty;
    public DateTime SupplyDate { get; set; }
    public int QuantityReceived { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal RetailPrice { get; set; }
    public decimal TotalAmount { get; set; }
}