using System;
using System.ComponentModel.DataAnnotations;

namespace Lab02.Domain.Entities
{
    public class StaffTask
    {
        public int Id { get; set; }

        public int StaffMemberId { get; set; }
        public StaffMember? StaffMember { get; set; }

        public int CabinId { get; set; }
        public Cabin? Cabin { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        public DateTime ScheduledTime { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "В роботі";
    }
}