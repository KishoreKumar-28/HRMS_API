using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    /// <summary>
    /// Attendance rows that can be regularized (before applying).
    /// </summary>
    public sealed record PendingRegularizationDto(
        long AttendanceId,
        DateOnly AttendanceDate,
        decimal? WorkingHours,
        decimal PolicyMinHours,
        string AttendanceStatus
    );

    /// <summary>
    /// Core DTO for Attendance Regularization entity
    /// </summary>
    public sealed record AttendanceRegularizationDto(
        long RegularizationId,
        long AttendanceId,
        int UserId,
        int RegularizationTypeId,
        int StatusId,
        string? Remarks,
        int? ReviewerUserId,
        string? ReviewerComments,
        DateTime? ReviewedAt,
        bool IsActive,
        int CreatedBy,
        int? EditedBy,
        DateTime CreatedAt,
        DateTime? EditedAt
    );

    /// <summary>
    /// Create payload when employee applies for regularization
    /// </summary>
    public sealed record AttendanceRegularizationCreateDto(
        long AttendanceId,
        DateOnly AttendanceDate,
        int RegularizationTypeId,
        string Remarks
    );

    /// <summary>
    /// Reviewer approves/rejects a single record
    /// </summary>
    public sealed record AttendanceRegularizationReviewDto(
        long RegularizationId,
        bool Approve,
        string? ReviewerComments
    );

    /// <summary>
    /// Reviewer approves/rejects multiple records
    /// </summary>
    public sealed record AttendanceRegularizationBulkReviewDto(
        IReadOnlyList<long> RegularizationIds,
        bool Approve,
        string? ReviewerComments
    );

    /// <summary>
    /// Request object for list with paging/filter/sort
    /// </summary>
    public sealed record RegularizationListRequestDto(
        int Page = 1,
        int PageSize = 20,
        int? Month = null,
        int? Year = null,
        string? Search = null,
        string? Status = null,
        int? DepartmentId = null,
        int? DesignationId = null,
        int? UserId = null,
        int? RegularizationId = null,
        string? SortBy = "Date",
        string? SortDir = "asc"
    );

    /// <summary>
    /// Grid item DTO for listing API
    /// </summary>
    public sealed record RegularizationListItemDto(
        long RegularizationId,
        DateOnly AttendanceDate,
        string? EmployeeCode,
        string EmployeeName,
        string DepartmentName,
        string DesignationName,
        string RegularizationTypeName,
        string Status,
        string? Remarks,
        string? ReviewerComments,
        DateTime SubmittedAt,
        DateTime? ReviewedAt
    );

    /// <summary>
    /// Generic paged result wrapper
    /// </summary>
    public sealed record PagedResult<T>(
        int Page,
        int PageSize,
        int TotalCount,
        IReadOnlyList<T> Items
    );
    public sealed class AttendanceRegularizationDetailDto
    {
        public long AttendanceId { get; set; }
        public DateOnly AttendanceDate { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string? AttendanceStatus { get; set; }

        public long RegularizationId { get; set; }
        public string? RegularizationType { get; set; }
        public string? RegularizationStatus { get; set; }
        public string? RegularizationRemarks { get; set; }
        public string? ReviewerComments { get; set; }
        public DateTime? ReviewedAt { get; set; }

        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }

        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
    }
    public sealed class PendingRegularizationDetailDto
    {
        public long AttendanceId { get; set; }
        public DateOnly AttendanceDate { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public decimal? WorkingHours { get; set; }
        public decimal? MinWorkingHoursRequired { get; set; }
        public string? AttendanceStatus { get; set; }
    }
    public sealed class PendingRegularizationRowDto
    {
        public int UserId { get; set; }
        public Guid CompanyId { get; set; }
        public short? BranchId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }

        public DateOnly AttendanceDate { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public string? Reason { get; set; } 
    }
}
