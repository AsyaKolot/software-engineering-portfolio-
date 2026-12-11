using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class PharmacyStock
{
    [Key]
    public int StockId { get; set; }
    public int PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    public int? MedicationId { get; set; }
    public Medication? Medication { get; set; }
    public int? ProductId { get; set; }
    public MedicalProduct? Product { get; set; }
    public int Quantity { get; set; }
}