using System.ComponentModel.DataAnnotations;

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
        [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be greater than 0.")]
        public int? EmpId { get; set; } = null;

        /// <summary>
        /// Gets or sets the reporting manager ID to filter leave history.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Reporting Manager ID must be greater than 0.")]
        public int? ReportingManagerId { get; set; } = null;

        /// <summary>
        /// Gets or sets the status to filter leave history.
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Status must be greater than or equal to 0.")]
        public int? Status { get; set; } = null;

        /// <summary>
        /// Gets or sets the page number for pagination.
        /// </summary>
        [Required(ErrorMessage = "Page Number is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than 0.")]
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Gets or sets the page size for pagination.
        /// </summary>
        [Required(ErrorMessage = "Page Size is required.")]
        [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
        public int PageSize { get; set; } = 12;

        /// <summary>
        /// Gets or sets the sort order ("asc" or "desc") for the results.
        /// </summary>
        [RegularExpression("^(asc|desc)$", ErrorMessage = "SortOrder must be 'asc' or 'desc'.")]
        public string? SortOrder { get; set; } = "desc";

        /// <summary>
        /// Gets or sets the field to sort by (e.g., "CreatedAt").
        /// </summary>
        [StringLength(50, ErrorMessage = "SortBy cannot be longer than 50 characters.")]
        public string? SortBy { get; set; } = "CreatedAt";

        /// <summary>
        /// Gets or sets the search term to filter leave history.
        /// </summary>
        [StringLength(100, ErrorMessage = "SearchTerm cannot be longer than 100 characters.")]
        public string? SearchTerm { get; set; } = null;

        /// <summary>
        /// Gets or sets the company ID to filter leave history.
        /// </summary>
        public Guid? CompanyId { get; set; } = null;

        /// <summary>
        /// Gets or sets the branch ID to filter leave history.
        /// </summary>
        public Guid? BranchId { get; set; } = null;

        /// <summary>
        /// Gets or sets the start date for the range filter.
        /// </summary>
        [DataType(DataType.Date)]
        public DateOnly? FromDate { get; set; } = null;

        /// <summary>
        /// Gets or sets the end date of the range, or null if no end date is specified.
        /// </summary>
        [DataType(DataType.Date)]
        public DateOnly? ToDate { get; set; } = null;
    }
}
