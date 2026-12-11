using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class MedicalDevice
{
    [Key]
    public int MedicalDevicesId { get; set; }
    public string SizeOrVolume { get; set; } = string.Empty;
    public bool IsSterile { get; set; }
    public string Material { get; set; } = string.Empty;
}