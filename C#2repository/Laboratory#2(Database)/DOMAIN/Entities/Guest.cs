using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab02.Domain.Entities
{
    public class Guest
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(50)]
        public string DocumentNumber { get; set; } = string.Empty;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public override string ToString() => $"{FullName} ({Phone})";
    }
}