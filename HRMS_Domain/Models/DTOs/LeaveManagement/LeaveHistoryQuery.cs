namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public class LeaveHistoryQuery
    {
        public int? EmpId { get; set; } = null;
        public int? ReportingManagerId { get; set; } = null;
        public int? Status { get; set; } = null;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public string? SortOrder { get; set; } = "desc"; // "asc" or "desc"
        public string? SortBy { get; set; } = "CreatedAt"; // e.g., "CreatedAt"
        public string? SearchTerm { get; set; } = null;
    }
}
