using System.ComponentModel.DataAnnotations;

namespace Data.Entities;

public class Reservation
{
    [Key]
    public int ReservationId { get; set; }
    public int PharmacyId { get; set; }
    public Pharmacy? Pharmacy { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int? MedicationId { get; set; }
    public Medication? Medication { get; set; }
    public int? ProductId { get; set; }
    public MedicalProduct? Product { get; set; }
    public DateTime ReservationDatetime { get; set; }
    public DateTime ExpiryDatetime { get; set; }
    public int StatusId { get; set; }
    public Status? Status { get; set; }
}