using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class MedicalEquipment
{
    [Key]
    public int MedicalEquipmentId { get; set; }
    public string Model { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public int WarrantyMonths { get; set; }
}