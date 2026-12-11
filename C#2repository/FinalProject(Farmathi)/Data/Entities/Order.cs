using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Order
{
    [Key]
    public int OrderId { get; set; }
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    public int? MedicationId { get; set; }
    public Medication? Medication { get; set; }
    public int? ProductId { get; set; }
    public MedicalProduct? Product { get; set; }
    public decimal ActualPrice { get; set; }
    public int Quantity { get; set; }
    public DateTime OrderDatetime { get; set; }
    public decimal TotalSum { get; set; }
}