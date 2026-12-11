using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab02.Domain.Entities
{
    public class StaffMember
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Shift { get; set; } = "Ранкова";

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "На зміні";

        public ICollection<StaffTask> Tasks { get; set; } = new List<StaffTask>();
    }
}