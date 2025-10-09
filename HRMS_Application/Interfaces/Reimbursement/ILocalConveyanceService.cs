using HRMS_Domain.Models.DTOs.Reimbursement;

/// <summary>
/// Handles Local Conveyance Reimbursement operations.
/// </summary>
public interface ILocalConveyanceService
{
    /// <summary>
    /// Creates a new local conveyance reimbursement.
    /// </summary>
    Task<int> CreateAsync(LocalConveyanceDto dto, int userId, Guid companyId, short branchId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing reimbursement.
    /// </summary>
    Task UpdateAsync(int id, LocalConveyanceDto dto, int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a reimbursement by its ID.
    /// </summary>
    Task<LocalConveyanceDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all reimbursements for a company.
    /// </summary>
    Task<(IEnumerable<LocalConveyanceDto> Items, int TotalCount)> GetAllAsync(
        Guid companyId,
        LocalConveyanceQueryParameters queryParams,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a reimbursement.
    /// </summary>
    Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Approves a reimbursement.
    /// </summary>
    Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Rejects a reimbursement.
    /// </summary>
    Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all pending reimbursements for a user.
    /// </summary>
    Task<IEnumerable<LocalConveyanceDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default);
    Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken);
    Task<int> GetCurrentStatusIdAsync(int reimbursementId, CancellationToken cancellationToken);
    Task UpdateStatusAsync(int reimbursementId, int newStatusId, int approvedByUserId, CancellationToken cancellationToken);

}
