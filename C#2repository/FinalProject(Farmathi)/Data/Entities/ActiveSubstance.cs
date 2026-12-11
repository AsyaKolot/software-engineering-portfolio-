using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class ActiveSubstance
{
    [Key]
    public int SubstanceId { get; set; }
    public string SubstanceName { get; set; } = string.Empty;
    public string PharmacologicalGroup { get; set; } = string.Empty;
}