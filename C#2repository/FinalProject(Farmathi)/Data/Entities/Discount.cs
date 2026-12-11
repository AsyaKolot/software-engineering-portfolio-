using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Discount
{
    [Key]
    public int DiscountId { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal MinAmount { get; set; }
}