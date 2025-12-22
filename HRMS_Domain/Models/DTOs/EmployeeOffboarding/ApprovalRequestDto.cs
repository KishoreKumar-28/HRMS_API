namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class ApprovalRequestDto
    {
        public long ApprovalId { get; set; }
        public int ApproverId { get; set; }
        public string ApproverRole { get; set; } = null!;

        public string Decision { get; set; } = null!;

        public string Remarks { get; set; } = null!;

        public DateOnly? LastWorkingDay { get; set; }

        public bool? WaiverOfNotice { get; set; }
    }
}
