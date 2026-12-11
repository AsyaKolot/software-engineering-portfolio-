using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Pharmacy
{
    [Key]
    public int PharmacyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string LegalEntity { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
}