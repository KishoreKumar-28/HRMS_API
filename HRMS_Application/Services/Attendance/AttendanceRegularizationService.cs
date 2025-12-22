using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Attendance;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.Helpers;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Biometric;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceRegularizationService : IAttendanceRegularizationService
    {
        private readonly IAttendanceRegularizationRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly PermissionSettings _permissions;
        private readonly INotificationService _notification;
        private readonly IEmailSender _emailSender;
        private readonly CurrentUserAccessor _me;
        private readonly string? _portalBaseUrl;
        private readonly IBiometricRepository _biometricRepository;
        private readonly IAttendancePunchRepository _attendancePunchRepository;


        public AttendanceRegularizationService(
            IAttendanceRegularizationRepository repo,
            IAuditRepository audit,
            IOptions<PermissionSettings> permissions,
            INotificationService notification,
            IEmailSender emailSender,
            CurrentUserAccessor me,
            IConfiguration config,
            IBiometricRepository biometricRepository,           
            IAttendancePunchRepository attendancePunchRepository
        )
        {
            _repo = repo;
            _audit = audit;
            _permissions = permissions.Value;
            _notification = notification;
            _emailSender = emailSender;
            _me = me;
            _portalBaseUrl = config.GetValue<string>("Portal:BaseUrl")
                               ?? config.GetValue<string>("PasswordReset:BaseUrl");

            _biometricRepository = biometricRepository;            
            _attendancePunchRepository = attendancePunchRepository;
        }

        public async Task<PagedResult<RegularizationListItemDto>> ListAsync(
               RegularizationListRequestDto req,
               CurrentUserAccessor me,
               CancellationToken ct)
        {
            var uid = me.UserIdInt();
            if (uid <= 0)
                throw new UnauthorizedAccessException("Invalid user.");

            var canViewAll = await me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationView, ct);
            var canViewTeam = await me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationViewTeam, ct);
            var canViewOwn = await me.HasPermissionAsync(uid, _permissions.Attendance.RegularizationViewOwn, ct);

            if (!canViewAll && !canViewTeam && !canViewOwn)
                throw new UnauthorizedAccessException("You do not have permission to view regularizations.");

            IQueryable<AttendanceRegularization> qry = await _repo.QueryAsync(ct);

            var loggedInUserCompanyId = me.CompanyId();

            // Permission scope - Follow GetLeaveHistory pattern
            if (req.UserId.HasValue && req.UserId.Value == uid && canViewOwn)
            {
                qry = qry.Where(r => r.UserId == uid);
            }
            else if (req.ReportingManagerId.HasValue && req.ReportingManagerId.Value == uid && canViewTeam)
            {
                qry = qry.Where(r => r.User.ReportingTo == uid);
            }
            else if (req.CompanyId.HasValue && req.CompanyId.Value == loggedInUserCompanyId && canViewAll)
            {
                qry = qry.Where(r => r.User.CompanyId == loggedInUserCompanyId);
            }
            else if (canViewAll)
            {
                if (req.DepartmentId.HasValue)
                    qry = qry.Where(r => r.User.DepartmentId == req.DepartmentId);
                if (req.DesignationId.HasValue)
                    qry = qry.Where(r => r.User.DesignationId == req.DesignationId);
            }
            else if (canViewTeam)
            {
                qry = qry.Where(r => r.User.ReportingTo == uid);
            }
            else if (canViewOwn)
            {
                qry = qry.Where(r => r.UserId == uid);
            }

            // Extra filters
            if (req.UserId.HasValue && !canViewAll && !canViewTeam && canViewOwn && req.UserId.Value != uid)
                throw new UnauthorizedAccessException("You can only view your own regularizations.");

            if (req.RegularizationId.HasValue)
                qry = qry.Where(r => r.RegularizationId == req.RegularizationId.Value);

            // Apply filters and fetch paginated items
            var paged = await ApplyFiltersAsync(qry, req, ct);

            // AUTO-MARK AS READ FOR MANAGER VIEW

            if (canViewAll || canViewTeam)
            {
                var regularizationIds = paged.Items
                    .Where(x => x.IsRead == false)   // only unread
                    .Select(x => x.RegularizationId)
                    .ToList();

                if (regularizationIds.Any())
                {
                    var unreadEntities = await _repo.GetManyAsync(regularizationIds, ct);

                    foreach (var e in unreadEntities)
                    {
                        e.IsRead = true;
                        e.EditedAt = DateTime.UtcNow;
                        e.EditedBy = uid;
                    }

                    await _repo.UpdateManyAsync(unreadEntities, ct);
                }
            }

            return paged;
        }
        public async Task<RegularizationListItemDto?> GetByIdAsync(
    long regularizationId, int requesterId,
    bool canViewAll, bool canViewTeam, bool canViewOwn,
    CancellationToken ct)
        {
            var entity = await _repo.GetWithUserAsync(regularizationId, ct);
            if (entity == null) return null;

            // Ownership / team check
            if (canViewOwn && !canViewAll && !canViewTeam && entity.UserId != requesterId)
                throw new UnauthorizedAccessException("You can only view your own records.");

            if (canViewTeam && !canViewAll && entity.User.ReportingTo != requesterId)
                throw new UnauthorizedAccessException("You can only view your team’s records.");

            return new RegularizationListItemDto(
                entity.RegularizationId,
                entity.AttendanceDate,
                entity.User.EmployeeCode,
                entity.User.UserName,
                entity.User.Department?.DepartmentName ?? "",
                entity.User.Designation?.DesignationName ?? "",
                entity.RegularizationType.RegularizationTypeName,
                entity.Status.StatusCode,
                entity.Remarks,
                entity.ReviewerComments,
                entity.CreatedAt,
                entity.ReviewedAt,
                entity.IsRead
            );
        }

        public async Task<IReadOnlyList<PendingRegularizationDto>> ListPendingAttendancesAsync(
            CurrentUserAccessor me, CancellationToken ct,
            DateOnly? from = null, DateOnly? to = null)
        {
            int userId = me.UserIdInt();
            Guard.Positive(userId, nameof(userId));

            AppLogger.Info($"[Service] Fetching pending attendances | User={userId}");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            // If user DID NOT supply date range → apply defaults
            DateOnly rangeFrom;
            DateOnly rangeTo;

            if (from is null && to is null)
            {
                rangeFrom = today.AddDays(-30);
                rangeTo = today.AddDays(-1);
            }
            else
            {
                rangeFrom = from ?? today.AddDays(-30);
                rangeTo = to ?? today;
            }

            // Keep within valid range but DO NOT push December into November
            var employee = await _repo.GetUserDetailsAsync(userId, ct);
            var dateOfJoining = employee?.JoiningDate ?? today;

            if (rangeFrom < dateOfJoining)
                rangeFrom = dateOfJoining;

            // DO NOT reduce user-selected `to` unless it exceeds today
            if (rangeTo > today)
                rangeTo = today;

            if (rangeFrom > rangeTo)
                (rangeFrom, rangeTo) = (rangeTo, rangeFrom);


            // 1. Load ALL attendance rows
            var attendanceRows = await _repo.GetAttendancesForUserRangeAsync(
                userId, rangeFrom, rangeTo, ct);

            // 2. Load policy once
            var policy = await _repo.GetPolicyByUserIdAsync(userId, ct);

            // Convert POLICY → MINUTES
            decimal minHoursDecimal = policy?.Policy?.MinWorkingHours ?? 0m;
            decimal minFullDayMinutes = TimeConversionHelper.DecimalHHmmToMinutes(minHoursDecimal);

            decimal graceMinutes = policy?.Policy?.GracePeriodMinutes ?? 0m;

            decimal halfDayDecimal = policy?.Policy?.HalfDayThresholdHours ?? 0m;
            decimal halfDayMinutes = TimeConversionHelper.DecimalHHmmToMinutes(halfDayDecimal);

            var finalList = new List<PendingRegularizationDto>();

            foreach (var att in attendanceRows)
            {
                DateOnly date = att.AttendanceDate;

                // Load leaves
                var leavesForDate = await _repo.GetLeavesForUserOnDateAsync(userId, date, ct);

                // Load shift
                var shift = await _repo.GetShiftForDateAsync(userId, date, ct);
                bool crossMidnight = shift?.CrossMidnight ?? false;

                // Window
                var (windowStart, windowEnd) =
                    AttendanceMergeHelper.GetShiftWindowStatic(date, crossMidnight);

                // Web punches
                var empCode = await _repo.GetEmployeeCodeAsync(userId, ct);
                var webPunches = await _attendancePunchRepository.ListDayPunchesAsync(
                    userId, date, crossMidnight, shift?.StartTime, shift?.EndTime, ct);

                // Bio punches
                List<BiometricPunchDto> bioPunches;
                try
                {
                    bioPunches = !string.IsNullOrWhiteSpace(empCode)
                        ? await _biometricRepository.GetLogsBetween(empCode, windowStart, windowEnd, ct)
                        : new List<BiometricPunchDto>();
                }
                catch
                {
                    bioPunches = new List<BiometricPunchDto>();
                }

                // Merge punches
                var events = AttendanceMergeHelper.MergePunchEvents(webPunches, bioPunches)
                    .Where(e => e.Timestamp.Year > 2000 && e.Timestamp < DateTime.UtcNow.AddDays(2))
                    .OrderBy(e => e.Timestamp)
                    .ToList();

                // Compute WORKING MINUTES
                decimal workingMinutes = 0m;

                var firstIn = events.FirstOrDefault(e => e.Type == AttendanceConstants.PTCheckIn)?.Timestamp;
                var lastOut = events.LastOrDefault(e => e.Type == AttendanceConstants.PTCheckOut)?.Timestamp;

                if (firstIn == null || lastOut == null)
                {
                    workingMinutes = att.WorkingHours.HasValue
                        ? TimeConversionHelper.DecimalHHmmToMinutes(att.WorkingHours.Value)
                        : 0m;
                }
                else
                {
                    if (lastOut < firstIn)
                        lastOut = lastOut.Value.AddDays(1);

                    decimal totalMin = (decimal)(lastOut.Value - firstIn.Value).TotalMinutes;

                    // Compute breaks
                    var breakPairs = new List<(DateTime start, DateTime end)>();
                    DateTime? openOut = null;

                    foreach (var ev in events)
                    {
                        if (ev.Type == AttendanceConstants.PTCheckOut && openOut == null)
                            openOut = ev.Timestamp;
                        else if (ev.Type == AttendanceConstants.PTCheckIn && openOut != null)
                        {
                            breakPairs.Add((openOut.Value, ev.Timestamp));
                            openOut = null;
                        }
                    }

                    decimal breakMin = (decimal)breakPairs.Sum(b => (b.end - b.start).TotalMinutes);
                    workingMinutes = totalMin - breakMin;
                    if (workingMinutes < 0) workingMinutes = 0m;
                }

                // Convert minutes → HH.mm for returning
                decimal workingHoursHHmm = TimeConversionHelper.MinutesToDecimalHHmm(workingMinutes);

                // Current status
                string status = att.AttendanceStatus?.StatusCode ?? AttendanceConstants.Absent;

                bool isFH = status == AttendanceConstants.FirstHalf;
                bool isSH = status == AttendanceConstants.SecondHalf;
                bool isAbsent = status == AttendanceConstants.Absent;

                // PREVENT duplicate regularization
                if (await _repo.ExistsAsync(userId, date, ct))
                    continue;

                // ------------------------- HALF DAY --------------------------
                if (isFH || isSH)
                {
                    int absentHalf = isFH ?
                        LeaveDayPartConstants.SecondHalf :
                        LeaveDayPartConstants.FirstHalf;

                    var coveringLeaves = leavesForDate
                        .Where(l => IsHalfCoveredByLeave(l, date, absentHalf))
                        .ToList();

                    if (!coveringLeaves.Any(l => l.LeaveStatus == LeaveStatusConstants.Approved) &&
                        !coveringLeaves.Any(l => l.LeaveStatus == LeaveStatusConstants.Pending))
                    {
                        finalList.Add(new PendingRegularizationDto
                        {
                            AttendanceId = att.AttendanceId,
                            AttendanceDate = date,
                            WorkingHours = workingHoursHHmm,
                            PolicyMinHours = minHoursDecimal,
                            AttendanceStatus = status
                        });
                    }

                    continue;
                }

                // ------------------------- ABSENT --------------------------
                if (isAbsent)
                {
                    bool approved = leavesForDate.Any(l => l.LeaveStatus == LeaveStatusConstants.Approved);
                    bool pending = leavesForDate.Any(l => l.LeaveStatus == LeaveStatusConstants.Pending);

                    if (!approved && !pending)
                    {
                        finalList.Add(new PendingRegularizationDto
                        {
                            AttendanceId = att.AttendanceId,
                            AttendanceDate = date,
                            WorkingHours = workingHoursHHmm,
                            PolicyMinHours = minHoursDecimal,
                            AttendanceStatus = status
                        });
                    }

                    continue;
                }

                // ------------------------- PRESENT BUT LOW HOURS --------------------------
                decimal effectiveMinutes = workingMinutes + graceMinutes;

                if (effectiveMinutes < minFullDayMinutes)
                {
                    finalList.Add(new PendingRegularizationDto
                    {
                        AttendanceId = att.AttendanceId,
                        AttendanceDate = date,
                        WorkingHours = workingHoursHHmm,
                        PolicyMinHours = minHoursDecimal,
                        AttendanceStatus = status
                    });
                }
            }

            return finalList.OrderBy(x => x.AttendanceDate).ToList();
        }
        public async Task<AttendanceRegularizationDto> ApplyAsync(
            AttendanceRegularizationCreateDto dto, int createdBy, CancellationToken ct)
        {
            Guard.NotNull(dto, nameof(dto));
            var alreadyExists = await _repo.ExistsAsync(createdBy, dto.AttendanceDate, ct);
            if (alreadyExists)
                throw new InvalidOperationException($"You have already applied for regularization on {dto.AttendanceDate:dd-MMM-yyyy}.");

            var pendingId = await _repo.GetStatusIdAsync(AttendanceConstants.Pending, ct);
            var reviewerId = await _repo.GetReviewerForUserAsync(createdBy, ct);

            DailyAttendance? daily = await _repo.GetDailyAsync(createdBy, dto.AttendanceDate, ct);
            if (daily == null)
            {
                var absentId = await _repo.GetStatusIdAsync(AttendanceConstants.Absent, ct);
                daily = new DailyAttendance
                {
                    UserId = createdBy,
                    AttendanceDate = dto.AttendanceDate,
                    AttendanceStatusId = absentId,
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };
                daily = await _repo.InsertDailyAsync(daily, ct);
            }

            var entity = new AttendanceRegularization
            {
                AttendanceId = daily.AttendanceId,
                AttendanceDate = dto.AttendanceDate,
                UserId = createdBy,
                RegularizationTypeId = dto.RegularizationTypeId,
                Remarks = dto.Remarks,
                StatusId = pendingId,
                ReviewerUserId = reviewerId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IsRead= false
            };

            entity = await _repo.CreateAsync(entity, ct);
            await _audit.AddAsync("AttendanceRegularization", entity.RegularizationId.ToString(), null,
                MapToAuditDto(entity), "[APPLY] Attendance Regularization", createdBy, ct);

            if (reviewerId.HasValue)
            {
                try
                {
                    var employeeName = await _repo.GetUserNameByIdAsync(createdBy, ct);
                    var managerEmail = await _repo.GetUserEmailByIdAsync(reviewerId.Value, ct);
                    var emailConfig = await _me.GetEmailConfigurationAsync(
                        ModuleConstants.Attendance, ModuleConstants.ApplyRegularization, ct);
                    // build email body from DB template
                    var html = emailConfig?.Body?
                        .Replace("{{ManagerName}}", await _repo.GetUserNameByIdAsync(reviewerId.Value, ct))
                        .Replace("{{EmployeeName}}", employeeName)
                        .Replace("{{AttendanceDate}}", dto.AttendanceDate.ToString("dd-MMM-yyyy"))
                        .Replace("{{PortalUrl}}", _portalBaseUrl ?? string.Empty)
                        ?? $"A regularization request has been submitted by {employeeName} for {dto.AttendanceDate:dd-MMM-yyyy}.";

                    // in-app notification
                    var notifiConfig = await _me.GetNotificationConfigurationAsync(
                        ModuleConstants.Attendance,
                        ModuleConstants.ApplyRegularization,
                        ct
                    );

                    string notifTitle = notifiConfig?.Title
                        ?? "Regularization Request Pending Review";

                    string notifMessage = notifiConfig?.Description?
                        .Replace("{{EmployeeName}}", employeeName)
                        .Replace("{{AttendanceDate}}", dto.AttendanceDate.ToString("dd-MMM-yyyy"))
                        ?? $"A regularization request has been submitted by {employeeName} for {dto.AttendanceDate:dd-MMM-yyyy}.";

                    string notifAction = notifiConfig?.Action
                        ?? NotificationActions.REGULARIZATION_REVIEW;

                    await _notification.SendNotificationAsync(
                        reviewerId.Value,
                        notifTitle,
                        notifMessage,
                        notifAction,
                        entity.RegularizationId.ToString(),
                        ct
                    );


                    // email notification
                    await _emailSender.SendEmail(
                        primaryToEmail: managerEmail,
                        subject: emailConfig?.Subject ?? "New Regularization Request",
                        bodyHtml: html,
                        toFromConfig: emailConfig?.ToAddress,
                        ccFromConfig: emailConfig?.CcAddress,
                        bccFromConfig: emailConfig?.BccAddress,
                        fromAddress: emailConfig?.FromAddress,
                        fromName: emailConfig?.FromName,
                        ct: ct);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[ApplyAsync] Email/Notification failed for Regularization {entity.RegularizationId}", ex);
                }
            }

            return Map(entity);
        }

        public async Task<AttendanceRegularizationDto> ReviewAsync(
            AttendanceRegularizationReviewDto dto,
            int reviewerUserId,
            CancellationToken ct,
            bool restrictToTeam = false)
        {
            var entity = await _repo.GetWithUserAsync(dto.RegularizationId, ct)
                ?? throw new InvalidOperationException("Regularization not found");

            if (restrictToTeam && entity.User.ReportingTo != reviewerUserId)
                throw new UnauthorizedAccessException("You can only review your team’s requests.");

            var newStatus = dto.Approve ? AttendanceConstants.Approved : AttendanceConstants.Rejected;
            entity.StatusId = await _repo.GetStatusIdAsync(newStatus, ct);
            entity.ReviewerUserId = reviewerUserId;
            entity.ReviewerComments = dto.ReviewerComments;
            entity.ReviewedAt = DateTime.UtcNow;
            entity.EditedBy = reviewerUserId;
            entity.EditedAt = DateTime.UtcNow;

            if (dto.Approve)
                await _repo.MarkAttendanceAsPresentAsync(entity.AttendanceId, reviewerUserId, ct);

            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendanceRegularization", entity.RegularizationId.ToString(), null,
                MapToAuditDto(entity), "[REVIEW] Attendance Regularization", reviewerUserId, ct);

            try
            {
                var employeeEmail = await _repo.GetUserEmailByIdAsync(entity.UserId, ct);
                var employeeName = await _repo.GetUserNameByIdAsync(entity.UserId, ct);
                var managerName = await _repo.GetUserNameByIdAsync(reviewerUserId, ct);

                var statusText = dto.Approve ? "Approved" : "Rejected";
                var color = dto.Approve ? "#4CAF50" : "#F44336";

                var emailConfig = await _me.GetEmailConfigurationAsync(
                    ModuleConstants.Attendance, ModuleConstants.RegularizationReview, ct);

                var html = emailConfig?.Body?
                    .Replace("{{EmployeeName}}", employeeName)
                    .Replace("{{AttendanceDate}}", entity.AttendanceDate.ToString("dd-MMM-yyyy"))
                    .Replace("{{Status}}", statusText)
                    .Replace("{{ManagerName}}", managerName)
                    .Replace("{{Color}}", color)
                    .Replace("{{PortalUrl}}", _portalBaseUrl ?? string.Empty)
                    ?? $"Your regularization for {entity.AttendanceDate:dd-MMM-yyyy} has been {statusText.ToLower()}.";
                var subject = emailConfig?.Subject? .Replace("{{Status}}", statusText)?? $"My Regularization {statusText}";

                var notifiConfig = await _me.GetNotificationConfigurationAsync(
                    ModuleConstants.Attendance,
                    ModuleConstants.RegularizationReview,
                    ct
                );

                string notifTitle = notifiConfig?.Title?
                    .Replace("{{Status}}", statusText)
                    ?? $"Regularization {statusText}";

                string notifMessage = notifiConfig?.Description?
                    .Replace("{{AttendanceDate}}", entity.AttendanceDate.ToString("dd-MMM-yyyy"))
                    .Replace("{{Status}}", statusText.ToLower())
                    .Replace("{{EmployeeName}}", employeeName)
                    ?? $"Your regularization for {entity.AttendanceDate:dd-MMM-yyyy} has been {statusText.ToLower()}.";

                string notifAction = notifiConfig?.Action
                    ?? NotificationActions.REGULARIZATION_VIEW;

                await _notification.SendNotificationAsync(
                    entity.UserId,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.RegularizationId.ToString(),
                    ct
                );


                await _emailSender.SendEmail(
                    primaryToEmail: employeeEmail,
                    subject: subject,
                    bodyHtml: html,
                    toFromConfig: emailConfig?.ToAddress,
                    ccFromConfig: emailConfig?.CcAddress,
                    bccFromConfig: emailConfig?.BccAddress,
                    fromAddress: emailConfig?.FromAddress,
                    fromName: emailConfig?.FromName,
                    ct: ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[ReviewAsync] Email/Notification failed for Regularization {entity.RegularizationId}", ex);
            }

            return Map(entity);
        }

        public async Task<string> ReviewBulkAsync(
            AttendanceRegularizationBulkReviewDto dto,
            int reviewerUserId,
            CancellationToken ct,
            bool restrictToTeam = false)
        {
            var items = await _repo.GetManyAsync(dto.RegularizationIds, ct);
            if (!items.Any()) return "No record(s) for regularization";

            if (restrictToTeam && items.Any(r => r.User.ReportingTo != reviewerUserId))
                throw new ForbiddenException("Some records are not in your team. Bulk review denied.");

            var newStatus = dto.Approve ? AttendanceConstants.Approved : AttendanceConstants.Rejected;
            var newStatusId = await _repo.GetStatusIdAsync(newStatus, ct);

            foreach (var e in items)
            {
                e.StatusId = newStatusId;
                e.ReviewerUserId = reviewerUserId;
                e.ReviewerComments = dto.ReviewerComments;
                e.ReviewedAt = DateTime.UtcNow;
                e.EditedBy = reviewerUserId;
                e.EditedAt = DateTime.UtcNow;

                if (dto.Approve)
                    await _repo.MarkAttendanceAsPresentAsync(e.AttendanceId, reviewerUserId, ct);
            }

            await _repo.UpdateManyAsync(items, ct);

            await _audit.AddAsync(
                "AttendanceRegularization",
                "BULK",
                null,
                new { dto.RegularizationIds, dto.Approve },
                "[BULK REVIEW]",
                reviewerUserId,
                ct);

            try
            {
                var managerName = await _repo.GetUserNameByIdAsync(reviewerUserId, ct);
                var statusText = dto.Approve ? "Approved" : "Rejected";
                var color = dto.Approve ? "#4CAF50" : "#F44336";

                var emailConfig = await _me.GetEmailConfigurationAsync(
                    ModuleConstants.Attendance, ModuleConstants.RegularizationReview, ct);

                foreach (var e in items)
                {
                    var employeeEmail = await _repo.GetUserEmailByIdAsync(e.UserId, ct);
                    var employeeName = await _repo.GetUserNameByIdAsync(e.UserId, ct);

                    var html = emailConfig?.Body?
                        .Replace("{{EmployeeName}}", employeeName)
                        .Replace("{{AttendanceDate}}", e.AttendanceDate.ToString("dd-MMM-yyyy"))
                        .Replace("{{Status}}", statusText)
                        .Replace("{{ManagerName}}", managerName)
                        .Replace("{{Color}}", color)
                        .Replace("{{PortalUrl}}", _portalBaseUrl ?? string.Empty)
                        ?? $"Your regularization for {e.AttendanceDate:dd-MMM-yyyy} has been {statusText.ToLower()}.";

                    var subject = emailConfig?.Subject?
                        .Replace("{{Status}}", statusText)
                        ?? $"My Regularization {statusText}";

                    var notifiConfig = await _me.GetNotificationConfigurationAsync(
                   ModuleConstants.Attendance,
                   ModuleConstants.RegularizationReview,
                   ct
               );

                    string notifTitle = notifiConfig?.Title?
                        .Replace("{{Status}}", statusText)
                        ?? $"Regularization {statusText}";

                    string notifMessage = notifiConfig?.Description?
                        .Replace("{{AttendanceDate}}", e.AttendanceDate.ToString("dd-MMM-yyyy"))
                        .Replace("{{Status}}", statusText.ToLower())
                        .Replace("{{EmployeeName}}", employeeName)
                        ?? $"Your regularization for {e.AttendanceDate:dd-MMM-yyyy} has been {statusText.ToLower()}.";

                    string notifAction = notifiConfig?.Action
                        ?? NotificationActions.REGULARIZATION_VIEW;

                    await _notification.SendNotificationAsync(
                        e.UserId,
                        notifTitle,
                        notifMessage,
                        notifAction,
                        e.RegularizationId.ToString(),
                        ct
                    );

                    // Send email
                    await _emailSender.SendEmail(
                        primaryToEmail: employeeEmail,
                        subject: subject,
                        bodyHtml: html,
                        toFromConfig: emailConfig?.ToAddress,
                        ccFromConfig: emailConfig?.CcAddress,
                        bccFromConfig: emailConfig?.BccAddress,
                        fromAddress: emailConfig?.FromAddress,
                        fromName: emailConfig?.FromName,
                        ct: ct);
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error("[BulkReview] Email/Notification failed during bulk regularization review", ex);
            }

            return $"Regularization for {items.Count} record(s) {(dto.Approve ? "approved" : "rejected")} successfully.";
        }

        public async Task<AttendanceRegularizationDetailDto?> GetAttendanceRegularizationDetailsAsync(
    long regularizationId,
    int requesterId,
    bool canViewAll,
    bool canViewTeam,
    bool canViewOwn,
    CancellationToken ct)
        {
            AttendanceRegularization? reg = null;

            reg = await _repo.GetWithUserAndAttendanceAsync(regularizationId, ct);


            if (reg == null)
                return null;

            if (canViewOwn && !canViewAll && !canViewTeam && reg.UserId != requesterId)
                throw new UnauthorizedAccessException("You can only view your own record.");

            if (canViewTeam && !canViewAll && reg.User.ReportingTo != requesterId)
                throw new UnauthorizedAccessException("You can only view your team’s record.");

            var statusCode = reg.Status?.StatusCode?.ToUpperInvariant();
            bool showReviewer = statusCode == AttendanceConstants.Approved || statusCode == AttendanceConstants.Rejected;
            string? reviewerName = showReviewer && reg.ReviewerUserId.HasValue
                                    ? await _repo.GetUserNameByIdAsync(reg.ReviewerUserId.Value, ct)
                                    : null;

            return new AttendanceRegularizationDetailDto
            {
                AttendanceId = reg.AttendanceId,
                AttendanceDate = reg.AttendanceDate,
                CheckInTime = reg.Attendance?.CheckInTime,
                CheckOutTime = reg.Attendance?.CheckOutTime,
                WorkingHours = reg.Attendance?.WorkingHours,
                AttendanceStatus = reg.Attendance?.AttendanceStatus?.StatusCode ?? "-",
                RegularizationId = reg.RegularizationId,
                RegularizationStatus = reg.Status?.StatusCode ?? "-",
                RegularizationRemarks = reg.Remarks,
                ReviewerComments = reg.ReviewerComments,
                ReviewedAt = reg.ReviewedAt,
                RegularizationType = reg.RegularizationType.RegularizationTypeName,
                ApprovedById = showReviewer ? reg.ReviewerUserId : null,
                ApprovedByName = showReviewer ? reviewerName : null,
                EmployeeName = reg.User?.UserName ?? "-",
                EmployeeCode = reg.User?.EmployeeCode ?? "-"
            };
        }
        public async Task<PendingRegularizationDetailDto?> GetAttendanceDetailsByIdAsync(
            int userId,
            long attendanceId,
            DateOnly attendanceDate,
            CancellationToken ct)
        {
            // ----------------- 1. Load or create pseudo DailyAttendance -----------------
            DailyAttendance? att = null;

            if (attendanceId > 0)
            {
                att = await _repo.GetDailyAsync(attendanceId, ct);
            }
            else
            {
                att = await _repo.GetDailyAsync(userId, attendanceDate, ct);

                if (att == null)
                {
                    att = new DailyAttendance
                    {
                        UserId = userId,
                        AttendanceDate = attendanceDate,
                        AttendanceStatusId = await _repo.GetStatusIdAsync(AttendanceConstants.Absent, ct),
                        CheckInTime = null,
                        CheckOutTime = null,
                        WorkingHours = null,
                        BreakHours = null
                    };
                }
            }

            // ----------------- 2. Load policy (MinHours + GraceMinutes) -----------------
            var policy = await _repo.GetPolicyByUserIdAsync(userId, ct);
            decimal minHours = policy?.Policy?.MinWorkingHours ?? 0;
            decimal graceMinutes = policy?.Policy?.GracePeriodMinutes ?? 0;
            decimal graceHours = Math.Round(graceMinutes / 60m, 2);

            // ----------------- 3. Load shift (TimeSpan) -----------------
            var shift = await _repo.GetShiftForDateAsync(userId, att?.AttendanceDate ?? attendanceDate, ct);
            bool crossMidnight = shift?.CrossMidnight ?? false;

            // ----------------- 4. Load employee code -----------------
            var empCode = await _repo.GetEmployeeCodeAsync(userId, ct);

            // ----------------- 5. Determine punch window -----------------
            var (windowStart, windowEnd) =
                AttendanceMergeHelper.GetShiftWindowStatic(att?.AttendanceDate ?? attendanceDate, crossMidnight);

            // ----------------- 6. Load Web Punches -----------------
            var webPunches = await _attendancePunchRepository.ListDayPunchesAsync(
                userId,
                att?.AttendanceDate ?? attendanceDate,
                crossMidnight,
                shift?.StartTime,    // TimeSpan OK
                shift?.EndTime,      // TimeSpan OK
                ct
            );

            // ----------------- 7. Load Biometric Punches -----------------
            var bioPunches = !string.IsNullOrWhiteSpace(empCode)
                ? await _biometricRepository.GetLogsBetween(empCode, windowStart, windowEnd, ct)
                : new List<BiometricPunchDto>();

            // ----------------- 8. Merge events -----------------
            var events = AttendanceMergeHelper.MergePunchEvents(webPunches, bioPunches);

            DateTime? firstIn = events
                .FirstOrDefault(e => e.Type == AttendanceConstants.PTCheckIn)
                ?.Timestamp;

            DateTime? lastOut = events
                .LastOrDefault(e => e.Type == AttendanceConstants.PTCheckOut)
                ?.Timestamp;

            // ----------------- 9. Compute working hours -----------------
            decimal? workingHours = null;

            if (firstIn != null && lastOut != null)
            {
                if (lastOut < firstIn)
                    lastOut = lastOut.Value.AddDays(1);

                decimal totalMinutes = (decimal)(lastOut.Value - firstIn.Value).TotalMinutes;
                workingHours = Math.Round(totalMinutes / 60m, 2);
            }

            // ----------------- 10. Return DTO -----------------
            return new PendingRegularizationDetailDto
            {
                AttendanceId = att.AttendanceId,
                AttendanceDate = att.AttendanceDate,
                CheckInTime = firstIn ?? att.CheckInTime,
                CheckOutTime = lastOut ?? att.CheckOutTime,
                WorkingHours = workingHours ?? att.WorkingHours,
                MinWorkingHoursRequired = minHours,
                AttendanceStatus = att.AttendanceStatusId > 0
                    ? await _repo.GetStatusCodeByIdAsync(att.AttendanceStatusId, ct)
                    : AttendanceConstants.Absent
            };
        }
        // shared filters
        private static async Task<PagedResult<RegularizationListItemDto>> ApplyFiltersAsync(IQueryable<AttendanceRegularization> qry, RegularizationListRequestDto req, CancellationToken ct)
        {
            if (req.Month.HasValue && req.Year.HasValue)
                qry = qry.Where(r => r.Attendance.AttendanceDate.Month == req.Month && r.Attendance.AttendanceDate.Year == req.Year);

            if (!string.IsNullOrWhiteSpace(req.Status))
                qry = qry.Where(r => r.Status.StatusCode == req.Status.ToUpper());

            if (!string.IsNullOrWhiteSpace(req.Search))
            {
                var s = req.Search.ToLower();

                //qry = qry.Where(r =>
                //   (r.User.UserName != null && r.User.UserName.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                //   (r.Remarks != null && r.Remarks.Contains(s, StringComparison.OrdinalIgnoreCase))
                //);

                qry = qry.Where(r =>
                (r.User.UserName != null && r.User.UserName.ToLower().Contains(s)) ||
                (r.Remarks != null && r.Remarks.ToLower().Contains(s))
                );

            }

            var total = await qry.CountAsync(ct);

            qry = req.SortBy?.ToLower() switch
            {
                "status" => req.SortDir == "desc" ? qry.OrderByDescending(r => r.Status.StatusCode) : qry.OrderBy(r => r.Status.StatusCode),
                "date" => req.SortDir == "desc" ? qry.OrderByDescending(r => r.Attendance.AttendanceDate) : qry.OrderBy(r => r.Attendance.AttendanceDate),
                _ => qry.OrderByDescending(r => r.CreatedAt)
            };

            var items = await qry.Skip((req.Page - 1) * req.PageSize).Take(req.PageSize)
                .Select(r => new RegularizationListItemDto(
                    r.RegularizationId,
                    r.Attendance.AttendanceDate,
                    r.User.EmployeeCode,
                    r.User.UserName,
                    r.User.Department != null ? r.User.Department.DepartmentName : "",
                    r.User.Designation != null ? r.User.Designation.DesignationName : "",
                    r.RegularizationType.RegularizationTypeName,
                    r.Status.StatusCode,
                    r.Remarks,
                    r.ReviewerComments,
                    r.CreatedAt,
                    r.ReviewedAt,
                    r.IsRead
                )).ToListAsync(ct);

            return new PagedResult<RegularizationListItemDto>(req.Page, req.PageSize, total, items);
        }
        public async Task<List<PendingRegularizationRowDto>> BuildRegularizationListForDateAsync(
            DateOnly date, CancellationToken ct)
        {
            var rawData = await _repo.LoadAllAttendanceInputsForDateAsync(date, ct);
            var result = new List<PendingRegularizationRowDto>();

            foreach (var row in rawData)
            {
                // Skip if already regularized or non-working
                if (row.IsHoliday || row.IsWeekOff || row.ExistingRegularization != null)
                    continue;

                var user = row.User;
                var att = row.Attendance;
                var leaves = row.Leaves;
                string? attStatus = att?.AttendanceStatus?.StatusCode;

                bool needsReg = false;
                string reason = "";

                // 1. FULL-DAY LEAVE (approved) → skip
                bool fullDayApproved = leaves.Any(l =>
                    l.LeaveStatus == LeaveStatusConstants.Approved &&
                    l.FromLeaveDayPart == LeaveDayPartConstants.FullDay &&
                    l.ToLeaveDayPart == LeaveDayPartConstants.FullDay);

                if (fullDayApproved)
                    continue;

                // 2. HALF-DAY ATTENDANCE LOGIC
                if (attStatus == AttendanceConstants.FirstHalf ||
                    attStatus == AttendanceConstants.SecondHalf)
                {
                    // Determine which half the employee is ABSENT in
                    int absentHalf =
                        attStatus == AttendanceConstants.FirstHalf
                            ? LeaveDayPartConstants.SecondHalf      // Present FH → Absent SH
                            : LeaveDayPartConstants.FirstHalf;      // Present SH → Absent FH

                    // Leaves that cover this absent half
                    var coveringLeaves = leaves.Where(l => IsHalfCoveredByLeave(l, date, absentHalf)).ToList();

                    if (coveringLeaves.Any())
                    {
                        // Approved → no regularization
                        if (coveringLeaves.Any(l => l.LeaveStatus == LeaveStatusConstants.Approved))
                            continue;

                        // Pending → user already applied, skip
                        if (coveringLeaves.Any(l => l.LeaveStatus == LeaveStatusConstants.Pending))
                            continue;

                        // Rejected leave → must regularize
                        if (coveringLeaves.Any(l => l.LeaveStatus == LeaveStatusConstants.Rejected))
                        {
                            needsReg = true;
                            reason = $"Half-day leave rejected";
                        }
                    }
                    else
                    {
                        // No leave covers that half → must regularize
                        needsReg = true;
                        reason = $"No half-day leave applied for absent half";
                    }

                    if (needsReg)
                    {
                        result.Add(BuildDto(row, reason, date));
                        continue;
                    }

                    continue;   // FH/SH covered by approved/pending leave
                }

                // 3. ABSENT LOGIC
                if (attStatus == AttendanceConstants.Absent)
                {
                    var coveringLeaves = leaves;

                    if (!coveringLeaves.Any())
                    {
                        needsReg = true;
                        reason = "Absent - No leave applied";
                        result.Add(BuildDto(row, reason, date));
                        continue;
                    }

                    bool anyApproved = coveringLeaves.Any(l => l.LeaveStatus == LeaveStatusConstants.Approved);
                    bool anyPending = coveringLeaves.Any(l => l.LeaveStatus == LeaveStatusConstants.Pending);

                    if (!anyApproved && !anyPending)
                    {
                        needsReg = true;
                        reason = "Absent - Leave rejected/not approved";
                        result.Add(BuildDto(row, reason, date));
                        continue;
                    }

                    continue; // absence covered by approved/pending leave
                }

                // 4. PUNCH LOGIC (fallback for PRESENT)
                var events = AttendanceMergeHelper.MergePunchEvents(row.WebPunches, row.BioPunches);

                if (!events.Any())
                {
                    result.Add(BuildDto(row, "No attendance captured", date));
                    continue;
                }

                var firstIn = events.FirstOrDefault(e => e.Type == AttendanceConstants.PTCheckIn)?.Timestamp;
                var lastOut = events.LastOrDefault(e => e.Type == AttendanceConstants.PTCheckOut)?.Timestamp;

                if (firstIn == null || lastOut == null)
                {
                    result.Add(BuildDto(row, "Incomplete In/Out punches", date));
                    continue;
                }

                if (lastOut < firstIn)
                    lastOut = lastOut.Value.AddDays(1);

                decimal workMinutes = (decimal)(lastOut.Value - firstIn.Value).TotalMinutes;
                decimal workHours = Math.Round(workMinutes / 60m, 2);

                var policy = await _repo.GetPolicyByUserIdAsync(user.UserId, ct);
                decimal minHours = policy?.Policy?.MinWorkingHours ?? 0;

                if (workHours < minHours)
                {
                    result.Add(BuildDto(row, $"Working hours {workHours} < required {minHours}", date));
                    continue;
                }
            }

            return result.OrderBy(r => r.UserId).ToList();
        }
        private bool IsHalfCoveredByLeave(LeaveTransaction leave, DateOnly date, int absentHalf)
        {
            int FH = LeaveDayPartConstants.FirstHalf;
            int SH = LeaveDayPartConstants.SecondHalf;
            int FD = LeaveDayPartConstants.FullDay;

            // Full-day explicit
            if (leave.FromLeaveDayPart == FD && leave.ToLeaveDayPart == FD)
                return true;

            // Middle day in multi-day leave → full day leave
            if (leave.FromDate < date && leave.ToDate > date)
                return true;

            // First day of multi-day leave
            if (leave.FromDate == date && leave.ToDate > date)
            {
                if (leave.FromLeaveDayPart == FH) return true;          // FH start → full-day
                if (leave.FromLeaveDayPart == SH) return absentHalf == SH;
            }

            // Last day of multi-day leave
            if (leave.FromDate < date && leave.ToDate == date)
            {
                if (leave.ToLeaveDayPart == SH) return true;            // SH end → full day
                if (leave.ToLeaveDayPart == FH) return absentHalf == FH;
            }

            // Single day leave
            if (leave.FromDate == date && leave.ToDate == date)
            {
                if (leave.FromLeaveDayPart == FH && leave.ToLeaveDayPart == FH)
                    return absentHalf == FH;

                if (leave.FromLeaveDayPart == SH && leave.ToLeaveDayPart == SH)
                    return absentHalf == SH;

                if (leave.FromLeaveDayPart == FH && leave.ToLeaveDayPart == SH)
                    return true; // full-day leave
            }

            return false;
        }

        private PendingRegularizationRowDto BuildDto(RawAttendanceBundle row, string reason, DateOnly date)
        {
            return new PendingRegularizationRowDto
            {
                UserId = row.User.UserId,
                CompanyId = row.User.CompanyId,
                BranchId = row.User.BranchId,
                UserName = row.User.UserName,
                Email = row.User.Email,
                DepartmentId = row.User.DepartmentId,
                TeamId = row.User.TeamId,
                AttendanceDate = date,
                CheckIn = row.Attendance?.CheckInTime?.ToString("HH:mm") ?? "",
                CheckOut = row.Attendance?.CheckOutTime?.ToString("HH:mm") ?? "",
                Reason = reason
            };
        }

        private static AttendanceRegularizationDto Map(AttendanceRegularization e) =>
            new AttendanceRegularizationDto(e.RegularizationId, e.AttendanceId, e.UserId, e.RegularizationTypeId,
                e.StatusId, e.Remarks, e.ReviewerUserId, e.ReviewerComments, e.ReviewedAt,
                e.IsActive, e.CreatedBy, e.EditedBy, e.CreatedAt, e.EditedAt);

        private static object MapToAuditDto(object entity)
        {
            return entity switch
            {
                AttendanceRegularization ar => new
                {
                    ar.RegularizationId,
                    ar.AttendanceId,
                    ar.UserId,
                    ar.RegularizationTypeId,
                    ar.StatusId,
                    ar.Remarks,
                    ar.ReviewerUserId,
                    ar.ReviewerComments,
                    ar.ReviewedAt,
                    ar.CreatedBy,
                    ar.EditedBy,
                    ar.CreatedAt,
                    ar.EditedAt
                },
                _ => entity
            };
        }
    }
}
