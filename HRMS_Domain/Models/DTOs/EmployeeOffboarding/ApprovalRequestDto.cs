namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class ApprovalRequestDto
    {
        public long ApprovalId { get; set; }
        public int ApproverId { get; set; }
        public string ApproverRole { get; set; } = null!;

        public string Decision { get; set; } = null!;

        public string? Feedback { get; set; }

        public DateOnly? EmploymentEndDate { get; set; }
        public bool? IsNoticeWaived { get; set; }
    }
}
