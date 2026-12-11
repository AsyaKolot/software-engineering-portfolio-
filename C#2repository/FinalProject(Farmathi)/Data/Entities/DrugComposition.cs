namespace Data.Entities;

public class DrugComposition
{
    public int SubstanceId { get; set; }
    public ActiveSubstance? Substance { get; set; }
    public int DrugId { get; set; }
    public decimal Dosage { get; set; }
    public string Unit { get; set; } = string.Empty;
}