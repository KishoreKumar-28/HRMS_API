using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    /// <inheritdoc />
    public sealed class CompOffService : ICompOffService
    {
        private readonly ICompOffRepository _repo;
        private readonly CurrentUserAccessor _me;
        private readonly ILeaveManagerService _leaveManagerService;
        private readonly INotificationService _notificationService;

        public CompOffService(
            ICompOffRepository repo,
            CurrentUserAccessor me,
            ILeaveManagerService leaveManagerService,
            INotificationService notificationService)
        {
            _repo = repo;
            _me = me;
            _leaveManagerService = leaveManagerService;
            _notificationService = notificationService;
        }
        /// <inheritdoc />
        public async Task CreateAsync(
            int userId,
            DateOnly workDate,
            decimal workedHours,
            decimal requiredHours,
            CancellationToken ct)
        {
            Guard.Positive(userId, "UserId");
            Guard.Positive(workedHours, nameof(workedHours));
            Guard.Positive(requiredHours, nameof(requiredHours));

            AppLogger.Info($"[CompOffService] Create | User={userId} | Date={workDate} | Worked={workedHours} | Required={requiredHours}");

            // Check duplicate
            var exists = await _repo.GetByUserAndDateAsync(userId, workDate, ct);
            if (exists != null)
            {
                AppLogger.Warn($"[CompOffService] Duplicate CompOff | User={userId} | Date={workDate}");
                throw new InvalidOperationException("Comp-Off already exists for this date.");
            }

            // Get pending status
            var pendingStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);

            var entity = new CompOffMaster
            {
                UserId = userId,
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                WorkDate = workDate,
                WorkedHours = workedHours,
                RequiredHours = requiredHours,
                StatusId = pendingStatusId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.CreateAsync(entity, "[CREATE] Manual Comp-Off creation", userId, ct);

            AppLogger.Info($"[CompOffService] Created successfully | CompOffId={entity.CompOffId}");
        }

        /// <inheritdoc />
        public async Task<PagedResult<CompOffDetailsDto>> GetMyCompOffsAsync(
            int userId,
            CompOffFilterDto filter,
            long? id,
            CancellationToken ct)
        {
            Guard.Positive(userId, "UserId");
            Guard.NotNull<CompOffFilterDto>(filter, "filter");
            Guard.Positive(filter.Page, "Page");
            Guard.Positive(filter.PageSize, "PageSize");

            AppLogger.Info($"[CompOffService] GetMyCompOffs | User={userId} | Id={id}");

            return await _repo.GetMyCompOffsPagedAsync(userId, filter, id, ct);
        }

        /// <inheritdoc />
        public async Task<PagedResult<CompOffDetailsDto>> GetPendingApprovalsPagedAsync(
            int reviewerId,
            CompOffFilterDto filter,
            long? id,
            CancellationToken ct)
        {
            Guard.Positive(reviewerId, "ReviewerId");
            Guard.NotNull(filter, "Filters");
            Guard.Positive(filter.Page, "Page");
            Guard.Positive(filter.PageSize, "PageSize");

            AppLogger.Info($"[CompOffService] GetPendingApprovals | Reviewer={reviewerId} | Id={id}");

            return await _repo.GetPendingForReviewerPagedAsync(reviewerId, filter, id, ct);
        }

        /// <inheritdoc />
        public async Task ReviewAsync(CompOffReviewDto dto, int reviewerId, CancellationToken ct)
        {
            Guard.NotNull(dto, "dto");
            Guard.Positive(dto.CompOffId, "CompOffId");

            AppLogger.Info($"[CompOffService] Review | Reviewer={reviewerId} | Id={dto.CompOffId}");

            var compOff = await _repo.GetByIdWithUserAsync(dto.CompOffId, ct)
                ?? throw new InvalidOperationException("Comp-Off record not found.");

            if (compOff.User?.ReportingTo != reviewerId)
                throw new UnauthorizedAccessException("You are not authorized to review this request.");

            if (dto.Approve)
            {
                await _repo.ApproveAsync(dto.CompOffId, dto.Remarks ?? "[APPROVED]", reviewerId, ct);
            }
            else
            {
                await _repo.RejectAsync(dto.CompOffId, dto.Remarks ?? "[REJECTED]", reviewerId, ct);
            }

            AppLogger.Info($"[CompOffService] Review COMPLETE | Reviewer={reviewerId} | Id={dto.CompOffId}");
        }

        /// <inheritdoc />
        public async Task BulkReviewAsync(CompOffBulkReviewDto dto, int reviewerId, CancellationToken ct)
        {
            Guard.NotNull(dto, "dto");
            Guard.Positive(dto.Ids.Count, "Ids");

            AppLogger.Info($"[CompOffService] BulkReview START | Reviewer={reviewerId} | Count={dto.Ids.Count}");

            if (dto.Approve)
                await _repo.BulkApproveAsync(dto.Ids, dto.Remarks ?? "[BULK APPROVE]", reviewerId, ct);
            else
                await _repo.BulkRejectAsync(dto.Ids, dto.Remarks ?? "[BULK REJECT]", reviewerId, ct);

            AppLogger.Info($"[CompOffService] BulkReview COMPLETE | Reviewer={reviewerId}");
        }
    }
}
