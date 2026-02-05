using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    /// <summary>
    /// Repository for Comp-Off operations including CRUD, approval workflow,
    /// listing, search, and shift-based utilities.
    /// </summary>
    public interface ICompOffRepository
    {
        /// <summary>
        /// Creates a new Comp-Off entry and writes audit logs.
        /// </summary>
        Task<CompOffMaster> CreateAsync(
            CompOffMaster entity,
            string reason,
            int createdBy,
            CancellationToken ct = default);

        /// <summary>
        /// Returns paginated list of Comp-Off records for a user.
        /// If Id is provided, returns only the specific record.
        /// </summary>
        Task<PagedResult<CompOffDetailsDto>> GetMyCompOffsPagedAsync(
            int userId,
            CompOffFilterDto filter,
            long? id,
            CancellationToken ct = default);

        /// <summary>
        /// Returns paginated list of pending Comp-Off requests for reviewer.
        /// If Id is provided, returns only that record.
        /// </summary>
        Task<PagedResult<CompOffDetailsDto>> GetPendingForReviewerPagedAsync(
            int reviewerId,
            CompOffFilterDto filter,
            long? id,
            CancellationToken ct = default);

        /// <summary>
        /// Gets a Comp-Off record for the given user and work date.
        /// </summary>
        Task<CompOffMaster?> GetByUserAndDateAsync(
            int userId,
            DateOnly workDate,
            CancellationToken ct = default);

        /// <summary>
        /// Approves a single Comp-Off request.
        /// </summary>
        Task<CompOffDetailsDto> ApproveAsync(
            long id,
            string reason,
            int approvedBy,
            CancellationToken ct = default);

        /// <summary>
        /// Begin a database transaction on the repository's DbContext. Caller is responsible for Commit/Rollback.
        /// </summary>
        Task BeginTransactionAsync(CancellationToken ct = default);

        /// <summary>
        /// Commit the currently open transaction started with <see cref="BeginTransactionAsync"/>.
        /// </summary>
        Task CommitTransactionAsync(CancellationToken ct = default);

        /// <summary>
        /// Rollback the currently open transaction started with <see cref="BeginTransactionAsync"/>.
        /// </summary>
        Task RollbackTransactionAsync(CancellationToken ct = default);

        /// <summary>
        /// Approve a comp-off when a transaction is already active. This method will NOT commit/rollback the transaction.
        /// </summary>
        Task<CompOffDetailsDto> ApproveInTransactionAsync(long id, string reason, int approvedBy, CancellationToken ct = default);

        /// <summary>
        /// Rejects a single Comp-Off request.
        /// </summary>
        Task RejectAsync(
            long id,
            string reason,
            int rejectedBy,
            CancellationToken ct = default);

        /// <summary>
        /// Bulk approves multiple Comp-Off IDs.
        /// </summary>
        Task BulkApproveAsync(
            IEnumerable<long> ids,
            string remarks,
            int reviewerId,
            CancellationToken ct = default);

        /// <summary>
        /// Bulk rejects multiple Comp-Off IDs.
        /// </summary>
        Task BulkRejectAsync(
            IEnumerable<long> ids,
            string remarks,
            int reviewerId,
            CancellationToken ct = default);

        /// <summary>
        /// Gets shift assigned to a user on a specific date.
        /// </summary>
        Task<Shift?> GetShiftForDateAsync(
            int userId,
            DateOnly date,
            CancellationToken ct = default);

        /// <summary>
        /// Returns AttendanceStatusId for the given status code.
        /// </summary>
        Task<int> GetStatusIdByCodeAsync(
            string statusCode,
            CancellationToken ct = default);

        /// <summary>
        /// Returns a single Comp-Off record with user information.
        /// </summary>
        Task<CompOffMaster?> GetByIdWithUserAsync(
            long id,
            CancellationToken ct = default);
        Task<CompOffDetailsDto> GetById(int id, CancellationToken ct);
        Task MarkAsReadAsync(IEnumerable<long> compOffIds, int reviewerId, CancellationToken ct);
    }
}
