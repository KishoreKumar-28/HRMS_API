using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;

/// <summary>
/// Service for managing Comp-Off operations including
/// listing, approval, rejection, and bulk review.
/// </summary>
public interface ICompOffService
{
    /// <summary>
    /// Creates a Comp-Off entry for the user for the specified work date
    /// using worked hours and required hours.
    /// </summary>
    Task CreateAsync(
        int userId,
        DateOnly workDate,
        decimal workedHours,
        decimal requiredHours,
        CancellationToken ct);

    /// <summary>
    /// Returns paginated Comp-Off list for the current user.
    /// If Id is provided, returns that single record.
    /// </summary>
    Task<PagedResult<CompOffDetailsDto>> GetMyCompOffsAsync(
        int userId,
        CompOffFilterDto filter,
        long? id,
        CancellationToken ct);

    /// <summary>
    /// Returns paginated list of pending approvals.
    /// If Id is provided, returns that single record.
    /// </summary>
    Task<PagedResult<CompOffDetailsDto>> GetPendingApprovalsPagedAsync(
        int reviewerId,
        CompOffFilterDto filter,
        long? id,
        CancellationToken ct);

    /// <summary>
    /// Review a single Comp-Off request.
    /// </summary>
    Task ReviewAsync(CompOffReviewDto dto, int reviewerId, CancellationToken ct);

    /// <summary>
    /// Bulk approve or reject multiple Comp-Off requests.
    /// </summary>
    Task BulkReviewAsync(CompOffBulkReviewDto dto, int reviewerId, CancellationToken ct);
    Task<CompOffDetailsDto> GetById(int id, CancellationToken ct);
    Task<CompOffMaster?> GetByUserAndDateAsync(int userId, DateOnly date, CancellationToken ct);
}
