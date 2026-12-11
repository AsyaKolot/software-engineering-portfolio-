using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Status
{
    [Key]
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
}