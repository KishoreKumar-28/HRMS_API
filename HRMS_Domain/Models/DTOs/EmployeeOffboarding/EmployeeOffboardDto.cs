namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class EmployeeOffboardDto
    {
        public long OffboardId { get; set; }

        public int EmpId { get; set; }

        public DateTime ResignationDate { get; set; }

        public DateTime? RequestedEndDate { get; set; }

        public int NoticeDays { get; set; }

        public DateTime EmploymentEndDate { get; set; }

        public bool? IsNoticeWaived { get; set; }

        public string? Remarks { get; set; }

        public string? ExitInterviewRemarks { get; set; }

        public string OffboardingStatus { get; set; } = null!;

        public DateTime? RelievingLetterSentAt { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }

}
