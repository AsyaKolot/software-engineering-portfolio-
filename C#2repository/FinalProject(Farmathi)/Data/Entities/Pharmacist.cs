using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Pharmacist
{
    [Key]
    public int PharmacistId { get; set; }
    public int PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    public string Qualification { get; set; } = string.Empty;
    public int ShiftCount { get; set; }
    public decimal Salary { get; set; }
}