using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }
    public int? DiscountId { get; set; }
    public Discount? Discount { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public decimal AccumulatedAmount { get; set; }
}