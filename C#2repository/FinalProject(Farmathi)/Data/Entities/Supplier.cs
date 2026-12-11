using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Supplier
{
    [Key]
    public int SupplierId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Edrpou { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
}