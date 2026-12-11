using System;
using System.ComponentModel.DataAnnotations;

namespace Lab02.Domain.Entities
{
    public class AdditionalService
    {
        public int Id { get; set; }

        public int BookingId { get; set; }
        public Booking? Booking { get; set; }

        [Required]
        [MaxLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        [Range(0, 50000)]
        public decimal Price { get; set; }

        public DateTime IssuedAt { get; set; }
        public bool IsReturned { get; set; }
    }
}