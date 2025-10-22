namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    /// <summary>
    /// Represents the query parameters for retrieving leave history records.
    /// </summary>
    public class LeaveHistoryQuery
    {
        /// <summary>
        /// Gets or sets the employee ID to filter leave history.
        /// </summary>
        public int? EmpId { get; set; } = null;

        /// <summary>
        /// Gets or sets the reporting manager ID to filter leave history.
        /// </summary>
        public int? ReportingManagerId { get; set; } = null;

        /// <summary>
        /// Gets or sets the status to filter leave history.
        /// </summary>
        public int? Status { get; set; } = null;

        /// <summary>
        /// Gets or sets the page number for pagination.
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Gets or sets the page size for pagination.
        /// </summary>
        public int PageSize { get; set; } = 12;

        /// <summary>
        /// Gets or sets the sort order ("asc" or "desc") for the results.
        /// </summary>
        public string? SortOrder { get; set; } = "desc";

        /// <summary>
        /// Gets or sets the field to sort by (e.g., "CreatedAt").
        /// </summary>
        public string? SortBy { get; set; } = "CreatedAt";

        /// <summary>
        /// Gets or sets the search term to filter leave history.
        /// </summary>
        public string? SearchTerm { get; set; } = null;

        /// <summary>
        /// Gets or sets the company ID to filter leave history.
        /// </summary>
        public Guid? CompanyId { get; set; } = null;

        // Add BranchId to filter leave history by branch
        /// <summary>
        /// Gets or sets the branch ID to filter leave history.
        /// </summary>
        public Guid? BranchId { get; set; } = null;
    }
}
