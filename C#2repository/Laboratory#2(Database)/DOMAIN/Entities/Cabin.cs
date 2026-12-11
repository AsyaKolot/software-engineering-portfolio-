using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab02.Domain.Entities
{
    public class Cabin
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public decimal PricePerNight { get; set; }

        [Required]
        [MaxLength(30)]
        public string OperationalStatus { get; set; } = "Доступний";

        [MaxLength(500)]
        public string InventoryCard { get; set; } = string.Empty;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}