namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class ApprovalRequestDto
    {
        public string? Decision { get; set; }
        public string? Remarks { get; set; }
        public int ApprovedBy { get; set; }
    }
}
 