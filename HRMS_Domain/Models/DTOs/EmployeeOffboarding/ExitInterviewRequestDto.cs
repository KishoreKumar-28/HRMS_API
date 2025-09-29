namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class ExitInterviewRequestDto
    {
        public int HrUserId { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }

    public class WithdrawResignationRequestDto
    {
        public int EmpId { get; set; }
    }
}
