using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab02.Domain.Entities
{
    public class Booking
    {
        public int Id { get; set; }

        public int CabinId { get; set; }
        public Cabin? Cabin { get; set; }

        public int GuestId { get; set; }
        public Guest? Guest { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        [Range(0, 1000000)]
        public decimal PrepaymentAmount { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Confirmed";

        [MaxLength(300)]
        public string SpecialRequests { get; set; } = string.Empty;

        public ICollection<AdditionalService> AdditionalServices { get; set; } = new List<AdditionalService>();
    }
}