namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class OffboardApprovalDto
    {
        public long ApprovalId { get; set; }

        public long OffboardId { get; set; }

        public int ApproverId { get; set; }

        public string ApproverRole { get; set; } = null!;

        public string? Decision { get; set; }

        public string? Remarks { get; set; }

        public DateOnly? LastWorkingDay { get; set; }

        public bool? WaiverOfNotice { get; set; }

        public DateTime? DecidedAt { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }
}
