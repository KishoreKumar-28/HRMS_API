using FirebaseAdmin.Messaging;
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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace HRMS_Application.Services.Attendance
{
    public sealed class CompOffService : ICompOffService
    {
        private readonly ICompOffRepository _repo;
        private readonly CurrentUserAccessor _me;
        private readonly ILeaveManagerService _leaveManagerService;
        private readonly INotificationService _notificationService;

        public CompOffService(ICompOffRepository repo, CurrentUserAccessor me, ILeaveManagerService leaveManagerService, INotificationService notificationService)
        {
            _repo = repo;
            _me = me;
            _leaveManagerService = leaveManagerService;
            _notificationService = notificationService;
        }

        public async Task<PagedResult<CompOffDetailsDto>> GetMyCompOffsAsync(int userId, CompOffFilterDto filter, CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            Guard.NotNull(filter, nameof(filter));
            Guard.Positive(filter.Page, nameof(filter.Page));
            Guard.Positive(filter.PageSize, nameof(filter.PageSize));

            var result = await _repo.GetMyCompOffsPagedAsync(userId, filter, ct);
            AppLogger.Info($"[CompOff] Paginated list for user | User={userId} | Page={filter.Page}");
            return result;
        }

        public async Task<PagedResult<CompOffDetailsDto>> GetPendingApprovalsPagedAsync(int reviewerId, CompOffFilterDto filter, CancellationToken ct)
        {
            Guard.Positive(reviewerId, nameof(reviewerId));
            Guard.NotNull(filter, nameof(filter));
            Guard.Positive(filter.Page, nameof(filter.Page));
            Guard.Positive(filter.PageSize, nameof(filter.PageSize));


            var result = await _repo.GetPendingForReviewerPagedAsync(reviewerId, filter, ct);
            AppLogger.Info($"[CompOff] Paginated pending list for reviewer | Reviewer={reviewerId} | Page={filter.Page}");
            return result;
        }

        public async Task CreateAsync(int userId, DateOnly workDate, decimal workedHours, decimal requiredHours, CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            Guard.Positive(workedHours, nameof(workedHours));
            Guard.Positive(requiredHours, nameof(requiredHours));
            var reportingTo = _me.ReportingToId();
            var exists = await _repo.GetByUserAndDateAsync(userId, workDate, ct);
            if (exists != null)
            {
                AppLogger.Warn($"[CompOff] Already exists for User={userId} on {workDate}");
                return;
            }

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
                CreatedBy = _me.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.CreateAsync(entity, "[CREATE] Auto-created Comp-Off after checkout", _me.UserIdInt(), ct);
            AppLogger.Info($"[CompOff] Created CompOff record | User={userId} | Date={workDate}");

            await _notificationService.SendNotificationAsync(
            reportingTo ?? 0,
            "Compensatory Off Request Pending Review",
            $"A compensatory off request has been submitted by UserId {userId} for {workDate:dd-MMM-yyyy}.",
            NotificationActions.COMPOFF_REVIEW,
            entity.CompOffId.ToString(),
            ct);

            AppLogger.Info($"Notification sent to manager {reportingTo} for comp off {entity.CompOffId}");
        }

        public async Task ReviewAsync(CompOffReviewDto dto, int reviewerId, CancellationToken ct)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.CompOffId, nameof(dto.CompOffId));
            var compOff = await _repo.GetByIdWithUserAsync(dto.CompOffId, ct);
            if (compOff is null)
                throw new InvalidOperationException("Comp-Off record not found.");

            if (compOff.User == null || compOff.User.ReportingTo != reviewerId)
                throw new UnauthorizedAccessException("You are not authorized to review this Comp-Off request.");

            var pendingStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);
            if (!compOff.IsActive || compOff.StatusId != pendingStatusId)
                throw new InvalidOperationException("Only pending and active Comp-Off requests can be reviewed.");

            if (dto.Approve)
            {
                // Credit Comp-Off balance to user account
                var leaveEntitlement = await _leaveManagerService.ValidateAndCreditCompOff(compOff, ct);

                if (leaveEntitlement.LeaveEntitlementId != 0)
                {
                    AppLogger.Info($"[CompOff] Compensatory Leave Entitled | CompOffId = {dto.CompOffId} | Approved = {dto.Approve} | Reviewer = {reviewerId}");
                   
                    await _repo.ApproveAsync(dto.CompOffId, dto.Remarks ?? "[APPROVE] Comp-Off credit approved", reviewerId, ct);
                    AppLogger.Info($"[CompOff] Approved CompOff record | User={compOff.UserId} | Date={compOff.WorkDate} | CompOffId={compOff.CompOffId}");

                    await _notificationService.SendNotificationAsync(
                    compOff.UserId,
                    "Compensatory Off Request Approved",
                    $"A compensatory off request has been approved by ReviewerId {reviewerId} for {compOff.WorkDate:dd-MMM-yyyy}.",
                    NotificationActions.COMPOFF_VIEW,
                    compOff.CompOffId.ToString(),
                    ct);
                    AppLogger.Info($"Notification sent to user {compOff.UserId} for approved comp off {compOff.CompOffId}");
                }
                else
                {
                    AppLogger.Error($"[CompOff] Compensatory off leave policy is not configured for this employee {compOff.UserId}");
                    throw new ArgumentException("No Compensatory off policy is configured for this employee.");
                }
            }
            else
            {
                await _repo.RejectAsync(dto.CompOffId, dto.Remarks ?? "[REJECT] Comp-Off credit rejected", reviewerId, ct);
                AppLogger.Info($"[CompOff] Rejected CompOff record | User={compOff.UserId} | Date={compOff.WorkDate} | CompOffId={compOff.CompOffId}");

                await _notificationService.SendNotificationAsync(
                compOff.UserId,
                "Compensatory Off Request Rejected",
                $"A compensatory off request has been rejected by ReviewerId {reviewerId} for {compOff.WorkDate:dd-MMM-yyyy}.",
                NotificationActions.COMPOFF_VIEW,
                compOff.CompOffId.ToString(),
                ct);
                AppLogger.Info($"Notification sent to user {compOff.UserId} for rejected comp off {compOff.CompOffId}");
            }

            AppLogger.Info($"[CompOff] Review processed | CompOffId={dto.CompOffId} | Approved={dto.Approve} | Reviewer={reviewerId}");
        }
    }
}
