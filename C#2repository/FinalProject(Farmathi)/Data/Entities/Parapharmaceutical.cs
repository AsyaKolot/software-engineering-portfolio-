using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Parapharmaceutical
{
    [Key]
    public int ParapharmaceuticalsId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string VolumeOrWeight { get; set; } = string.Empty;
    public string ApplicationArea { get; set; } = string.Empty;
}