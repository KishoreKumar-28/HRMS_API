using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Services.LeaveManagement;
using HRMS_Application.Services.Notifications;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.UserManagement;
using NLog.Filters;

namespace HRMS_Application.Services.Attendance
{
    /// <inheritdoc />
    public sealed class CompOffService : ICompOffService
    {
        private readonly ICompOffRepository _repo;
        private readonly CurrentUserAccessor _me;
        private readonly IUserManagement _userRepo;
        private readonly IEmailSender _emailSender;
        private readonly INotificationService _notification;
        private readonly INotificationConfigurationService _notifConfigService;
        private readonly ILeaveManagerService _leaveManagerService;

        public CompOffService(
            ICompOffRepository repo,
            CurrentUserAccessor me,
            IUserManagement userRepo,
            IEmailSender emailSender,
            INotificationService notificationService,
            INotificationConfigurationService notifConfigService,
            ILeaveManagerService leaveManagerService
        )
        {
            _repo = repo;
            _me = me;
            _userRepo = userRepo;
            _emailSender = emailSender;
            _notification = notificationService;
            _notifConfigService = notifConfigService;
            _leaveManagerService = leaveManagerService;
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

            AppLogger.Info($"[CompOffService] Create | User={userId} | Date={workDate}");

            // Check duplicate
            var exists = await _repo.GetByUserAndDateAsync(userId, workDate, ct);
            if (exists != null)
                throw new InvalidOperationException("Comp-Off already exists for this date.");

            // Get pending status
            var pendingStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);

            // Create entity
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

            var applicant = await _userRepo.GetByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Applicant not found.");

            if (applicant.ReportingTo == null)
            {
                AppLogger.Warn($"[CompOffService] No Reporting Manager found for User={userId}");
                return;
            }

            var manager = await _userRepo.GetByIdAsync(applicant.ReportingTo.Value, ct)
                ?? throw new KeyNotFoundException("Reporting Manager not found.");

            // Email Configuration
            var emailConfig = await _me.GetEmailConfigurationAsync(
                entity.CompanyId,
                entity.BranchId,
                ModuleConstants.Attendance,
                ModuleConstants.CompOffRequest,
                ct);

            if (emailConfig != null)
            {
                string body = emailConfig.Body
                    .Replace("{{EmployeeName}}", applicant.UserName)
                    .Replace("{{ReviewerName}}", manager.UserName)
                    .Replace("{{Status}}", "PENDING")
                    .Replace("{{CompOffDate}}", entity.WorkDate.ToString())
                    .Replace("{{Reason}}", "New Comp-Off request submitted")
                    .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString());

                string subject = emailConfig.Subject
                    .Replace("{{Status}}", "PENDING")
                    .Replace("{{ReviewerName}}", manager.UserName);

                await _emailSender.SendEmail(
                    manager.Email,
                    subject,
                    body,
                    emailConfig.ToAddress,
                    emailConfig.CcAddress,
                    emailConfig.BccAddress,
                    emailConfig.FromAddress,
                    emailConfig.FromName,
                    ct
                );

                AppLogger.Info($"[CompOffService] Email sent to manager {manager.UserName}");
            }

            // Notification configuration
            var notifConfigList = await _notifConfigService.GetByCompanyModuleAsync(
                entity.CompanyId,
                entity.BranchId,
                ModuleConstants.Attendance,
                ModuleConstants.CompOffRequest,
                ct);

            var notifConfig = notifConfigList?.FirstOrDefault();

            string notifTitle = notifConfig?.Title
                ?? "New Comp-Off Request Submitted";

            string notifMessage = notifConfig?.Description
                ?? $"{applicant.UserName} has submitted a new Comp-Off request.";

            await _notification.SendNotificationAsync(
                manager.UserId,
                notifTitle,
                notifMessage,
                notifConfig?.Action ?? NotificationActions.COMPOFF_REVIEW,
                entity.CompOffId.ToString(),
                ct
            );

            AppLogger.Info($"[CompOffService] Notification sent to manager {manager.UserId}");
        }

        /// <inheritdoc />
        public async Task<PagedResult<CompOffDetailsDto>> GetMyCompOffsAsync(
            int userId,
            CompOffFilterDto filter,
            long? id,
            CancellationToken ct)
        {
            Guard.Positive(userId, "UserId");
            Guard.NotNull(filter, "filter");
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

            var paged = await _repo.GetPendingForReviewerPagedAsync(reviewerId, filter, id, ct);

            // AUTO MARK AS READ FOR MANAGER VIEW
            var unreadIds = paged.Items
                .Where(x => x.IsRead == false)
                .Select(x => x.CompOffId)
                .ToList();

            if (unreadIds.Any())
            {
                await _repo.MarkAsReadAsync(unreadIds, reviewerId, ct);
                AppLogger.Info($"[CompOffService] Marked {unreadIds.Count} CompOff records as read.");
            }

            return paged;
        }

        /// <inheritdoc />
        public async Task ReviewAsync(CompOffReviewDto dto, int reviewerId, CancellationToken ct)
        {
            Guard.NotNull(dto, "dto");
            Guard.Positive(dto.CompOffId, "CompOffId");

            AppLogger.Info($"[CompOff] Review | Reviewer={reviewerId} | Id={dto.CompOffId}");

            var compOff = await _repo.GetByIdWithUserAsync(dto.CompOffId, ct)
                ?? throw new InvalidOperationException("Comp-Off record not found.");

            if (compOff.User?.ReportingTo != reviewerId)
                throw new UnauthorizedAccessException("Not authorized to review.");

            var applicant = compOff.User;
            var reviewer = await _userRepo.GetByIdAsync(reviewerId, ct);

            // Email configuration
            var emailConfig = await _me.GetEmailConfigurationAsync(
                compOff.CompanyId,
                compOff.BranchId,
                ModuleConstants.Attendance,
                ModuleConstants.CompOffReview,
                ct
            );

            if (emailConfig == null)
                throw new InvalidOperationException("Email configuration missing.");

            bool approve = dto.Approve;
            string status = approve ? "APPROVED" : "REJECTED";

                // Update DB (audit already handled inside repository)
            if (approve)
            {
                // We need to perform entitlement crediting and approval atomically.
                // Begin transaction on repository, call leave manager to credit entitlement (which uses the same DbContext),
                // then approve within the same transaction. Commit if all succeeds, rollback on error.
                await _repo.BeginTransactionAsync(ct);
                try
                {
                    // Credit Comp-Off balance to user account
                    var leaveEntitlement = await _leaveManagerService.ValidateAndCreditCompOff(compOff, ct);

                    if (leaveEntitlement == null || leaveEntitlement.LeaveEntitlementId == 0)
                    {
                        AppLogger.Error($"[CompOff] Compensatory off leave policy is not configured or entitlement failed for employee {compOff.UserId}");
                        await _repo.RollbackTransactionAsync(ct);
                        throw new ArgumentException("No Compensatory off policy is configured for this employee or entitlement could not be credited.");
                    }

                    // Approve comp-off within the same transaction
                    var approvedCompOff = await _repo.ApproveInTransactionAsync(dto.CompOffId, dto.Remarks ?? "[APPROVED]", reviewerId, ct);

                    AppLogger.Info($"[CompOff] Approved CompOff record | User={compOff.UserId} | Date={compOff.WorkDate} | CompOffId={compOff.CompOffId}");

                    AppLogger.Info($"[CompOff] Compensatory Leave Entitled | CompOffId = {dto.CompOffId} | Approved = {dto.Approve} | Reviewer = {reviewerId} | EntitlementId = {leaveEntitlement.LeaveEntitlementId}");

                    await _repo.CommitTransactionAsync(ct);
                }
                catch (Exception)
                {
                    try
                    {
                        await _repo.RollbackTransactionAsync(ct);
                    }
                    catch (Exception exRollback)
                    {
                        AppLogger.Error($"[CompOff] Transaction rollback failed: {exRollback.Message}");
                    }

                    throw;
                }
            }
            else
            {
                await _repo.RejectAsync(dto.CompOffId, dto.Remarks ?? "[REJECTED]", reviewerId, ct);
            }

            // Build Email Body
            string body = emailConfig.Body
                .Replace("{{EmployeeName}}", applicant.UserName)
                .Replace("{{ReviewerName}}", reviewer?.UserName)
                .Replace("{{Status}}", status)
                .Replace("{{CompOffDate}}", compOff.WorkDate.ToString())
                .Replace("{{Reason}}", dto.Remarks ?? status)
                .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString());

            string subject = emailConfig.Subject
                .Replace("{{Status}}", status)
                .Replace("{{ReviewerName}}", reviewer.UserName);

            // Send Email
            await _emailSender.SendEmail(
                applicant.Email,
                subject,
                body,
                emailConfig.ToAddress,
                emailConfig.CcAddress,
                emailConfig.BccAddress,
                emailConfig.FromAddress,
                emailConfig.FromName,
                ct
            );

            // Notification config
            var notifConfig = await _notifConfigService.GetByCompanyModuleAsync(
                compOff.CompanyId,
                compOff.BranchId,
                ModuleConstants.Attendance,
                ModuleConstants.CompOffReview,
                ct
            );
            var notconfig = notifConfig.FirstOrDefault();
            string notifTitle = notconfig?.Title ?? $"Comp-Off {status}";
            string notifMessage = notconfig?.Description
                ?? $"Your Comp-Off request has been {status.ToLower()} by {reviewer.UserName}.";

            await _notification.SendNotificationAsync(
                applicant.UserId,
                notifTitle,
                notifMessage,
                notconfig?.Action ?? NotificationActions.COMPOFF_VIEW,
                dto.CompOffId.ToString(),
                ct
            );
        }

        public async Task BulkReviewAsync(CompOffBulkReviewDto dto, int reviewerId, CancellationToken ct)
        {
            Guard.NotNull(dto, "dto");
            Guard.Positive(dto.Ids.Count, "Ids");

            AppLogger.Info($"[CompOff] BulkReview | Reviewer={reviewerId}");

            foreach (var id in dto.Ids)
            {
                try
                {
                    await ReviewAsync(
                        new CompOffReviewDto
                        (id, dto.Approve, dto.Remarks),
                        reviewerId,
                        ct
                    );
                }
                catch (Exception ex)
                {
                    AppLogger.Warn($"[BulkReview] Skipped Id={id} | Reason={ex.Message}");
                }
            }
        }

        public Task<CompOffDetailsDto> GetById(int id, CancellationToken ct)
            => _repo.GetById(id, ct);
        public async Task<CompOffMaster?> GetByUserAndDateAsync(int userId, DateOnly date, CancellationToken ct)
        {
            return await _repo.GetByUserAndDateAsync(userId, date, ct);
        }
    }
}
