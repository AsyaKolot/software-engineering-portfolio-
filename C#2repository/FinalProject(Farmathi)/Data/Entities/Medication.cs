using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Medication
{
    [Key]
    public int MedicationId { get; set; }
    public int DrugId { get; set; }
    public string TradeName { get; set; } = string.Empty;
    public bool IsPrescription { get; set; }
    public string StorageType { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int ManufacturerId { get; set; }
    public Manufacturer? Manufacturer { get; set; }
}