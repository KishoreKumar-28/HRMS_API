namespace HRMS_Domain.Models.DTOs.Response
{
    public class LeaveDaysResponse
    {
        public int EmpId { get; set; }
        public string? EmployeeName { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public decimal TotalCalendarDays { get; set; }
        public decimal TotalLeaveDays { get; set; }
    }
}
