using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.AssignShift
{
    public class AssignShiftDto
    {
        public int AssignShiftId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public short ShiftId { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }

        [Required]
        public DateTime EffectiveFrom { get; set; }

        [Required]
        public DateTime EffectiveTo { get; set; }
    }
}
