namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class InitiateResignationRequestDto
    {
        public int EmpId { get; set; }
        public string? Remarks { get; set; }
    }
}
