namespace HRMS_Domain.Models.DTOs.AppraisalCycle
{
    public class EligibleEmployeeDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
    }

    public class AssignAppraisalCycleDto
    {
        public int CycleId { get; set; }
        public List<int> UserIds { get; set; } = new();
    }
}
