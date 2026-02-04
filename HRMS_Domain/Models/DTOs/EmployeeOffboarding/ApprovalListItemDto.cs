namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class ApprovalListItemDto
    {
        public long OffboardId { get; set; }
        public string EmpCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime ResignationDate { get; set; }
        public DateTime LastWorkingDay { get; set; }
        public DateTime? RequestedEndDate { get; set; }
        public int NoticeDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Feedback { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
