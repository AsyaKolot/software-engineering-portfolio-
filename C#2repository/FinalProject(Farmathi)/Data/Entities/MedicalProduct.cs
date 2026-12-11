using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class MedicalProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int? MedicalDevicesId { get; set; }
    public int? MedicalEquipmentId { get; set; }
    public int? ParapharmaceuticalsId { get; set; }
    public decimal Price { get; set; }
    public int ManufacturerId { get; set; }
    public Manufacturer? Manufacturer { get; set; }
}