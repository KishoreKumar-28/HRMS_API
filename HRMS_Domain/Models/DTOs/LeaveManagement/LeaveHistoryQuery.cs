namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public class LeaveHistoryQuery
    {
        public int? EmpId { get; set; }
        public int? ReportingManagerId { get; set; }
        public int? Status { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortOrder { get; set; } = "desc"; // "asc" or "desc"
        public string? SortBy { get; set; } // e.g., "CreatedAt"
    }
}
