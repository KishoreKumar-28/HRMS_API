using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Scheduler;
using HRMS_Application.Services.BackgroundService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Scheduler;
using HRMS_Domain.Utilities.Attendance;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HRMS_Application.Services.Scheduler.AttendanceRecalculationFilteredInvoker;

namespace HRMS_Application.Services.Scheduler
{
    /// <summary>
    /// Manual execution wrapper for background schedulers.
    /// </summary>
    public sealed class SchedulerService : ISchedulerService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SchedulerService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task RunRegularizationReminderFilteredAsync(RegularizationReminderFilterDto req, CancellationToken ct)
        {
            AppLogger.Info("[SchedulerService] Manual trigger: Regularization Reminder (Filtered)");

            using var scope = _scopeFactory.CreateScope();

            var reminder = scope.ServiceProvider.GetRequiredService<DailyRegularizationReminderServiceInvoker>();
            await reminder.ExecuteFilteredAsync(req, ct);
        }

        public async Task RunAttendanceRecalculationFilteredAsync(
            RegularizationReminderFilterDto req,
            CancellationToken ct)
        {
            AppLogger.Info("[SchedulerService] Manual trigger: Attendance Recalculation (Filtered)");

            using var scope = _scopeFactory.CreateScope();
            var invoker = scope.ServiceProvider.GetRequiredService<AttendanceRecalculationFilteredInvoker>();

            await invoker.ExecuteFilteredAsync(req, ct);
        }
        public async Task RunRegularizationPeriodReminderAsync(
            RegularizationReminderFilterDto req, CancellationToken ct)
        {
            AppLogger.Info("[SchedulerService] Manual trigger: Regularization Period Reminder");

            using var scope = _scopeFactory.CreateScope();
            var invoker = scope.ServiceProvider.GetRequiredService<RegularizationPeriodReminderInvoker>();

            await invoker.ExecuteAsync(req, ct);
        }


    }

    /// <summary>
    /// Invoker for daily regularization reminder (wrapper around the background service logic).
    /// </summary>
    public sealed class DailyRegularizationReminderServiceInvoker
    {
        private readonly DailyRegularizationReminderService _service;

        public DailyRegularizationReminderServiceInvoker(DailyRegularizationReminderService svc)
        {
            _service = svc;
        }

        public Task ExecuteFilteredAsync(RegularizationReminderFilterDto req, CancellationToken ct)
            => _service.RunFilteredForApiInvocation(req, ct);
    }
    public sealed class AttendanceRecalculationFilteredInvoker
    {
        private readonly IAttendancePunchService _service;
        private readonly IUserManagement _filterRepo;
        private readonly CurrentUserAccessor _me;

        public AttendanceRecalculationFilteredInvoker(
            IAttendancePunchService punchService,
            IUserManagement filterRepo,
            CurrentUserAccessor me)
        {
            _service = punchService;
            _filterRepo = filterRepo;
            _me = me;
        }

        public async Task ExecuteFilteredAsync(RegularizationReminderFilterDto req, CancellationToken ct)
        {
            // Fetch users based on filters
            var userIds = await _filterRepo.GetUserListAsync(_me.CompanyId(), _me.BranchId(), req.UserId, null,
                req.DepartmentId, req.TeamId, null, true, ct);

            if (!userIds.Any())
            {
                AppLogger.Warn("[FilteredRecalc] No users matched the filter.");
                return;
            }

            var from = req.FromDate;
            var to = req.ToDate;

            foreach (var uid in userIds)
            {
                await _service.RecalculateAttendanceAsync(uid.UserId, from, to, ct);
            }
        }
        public sealed class RegularizationPeriodReminderInvoker
        {
            private readonly IAttendanceRegularizationRepository _repo;
            private readonly IUserManagement _userRepo;
            private readonly IEmailSender _mailer;
            private readonly CurrentUserAccessor _me;
            private readonly string _portalBaseUrl;

            public RegularizationPeriodReminderInvoker(
                IAttendanceRegularizationRepository repo,
                IUserManagement userRepo,
                IEmailSender mailer,
                CurrentUserAccessor me,
                IConfiguration config)
            {
                _repo = repo;
                _userRepo = userRepo;
                _mailer = mailer;
                _me = me;
                _portalBaseUrl = config.GetValue<string>("Portal:BaseUrl")
                           ?? config.GetValue<string>("PasswordReset:BaseUrl");
            }

            public async Task ExecuteAsync(RegularizationReminderFilterDto req, CancellationToken ct)
            {
                try
                {
                    AppLogger.Info($"[PeriodReminder] Started. From={req.FromDate:yyyy-MM-dd} To={req.ToDate:yyyy-MM-dd} UserId={req.UserId} DeptId={req.DepartmentId} TeamId={req.TeamId}");

                    // Load attendance for whole range
                    var raw = await _repo.LoadAttendanceInputsForRangeAsync(req.FromDate, req.ToDate, ct);
                    AppLogger.Info($"[PeriodReminder] Loaded raw attendance bundles: {raw?.Count ?? 0}");

                    // Convert raw → pending list (existing logic reused)
                    var pending = RegularizationRangeProcessor.BuildRangePendingList(raw, req);
                    AppLogger.Info($"[PeriodReminder] Pending regularizations identified: {pending.Count}");

                    if (!pending.Any())
                    {
                        AppLogger.Info("[PeriodReminder] No pending found.");
                        return;
                    }

                    // Load user list from existing repo method
                    var users = await _userRepo.GetUserListAsync(
                        _me.CompanyId(),
                        _me.BranchId(),
                        req.UserId, null,
                        req.DepartmentId, req.TeamId,
                        null,
                        true,
                        ct
                    );

                    var usersCount = users == null ? 0 : users.Count();
                    AppLogger.Info($"[PeriodReminder] Users loaded for filtering: {usersCount}");

                    var grouped =
                        (from p in pending
                         join u in users on p.UserId equals u.UserId
                         group p by new
                         {
                             u.ReportingTo,
                             ManagerEmail = u.ReportingToNavigation != null
                                            ? u.ReportingToNavigation.Email
                                            : ""
                         }
                         into g
                         select g).ToList();

                    AppLogger.Info($"[PeriodReminder] Pending items grouped by manager: {grouped.Count}");

                    // Fetch template
                    var cfg = await _me.GetEmailConfigurationAsync(
                        _me.CompanyId(),
                        (short)_me.BranchId(),
                        ModuleConstants.Attendance,
                        ModuleConstants.RegularizationPeriodReminder,
                        ct);

                    if (cfg == null)
                    {
                        AppLogger.Warn("[PeriodReminder] Email configuration not found. Aborting reminders.");
                        return;
                    }

                    foreach (var g in grouped)
                    {
                        // SAFETY: Resolve Manager Email

                        string managerEmail = g.Key.ManagerEmail?.Trim() ?? "";

                        if (string.IsNullOrWhiteSpace(managerEmail))
                        {
                            AppLogger.Warn($"[PeriodReminder] Skipped: Manager has no email. ManagerId={g.Key.ReportingTo}");
                            continue;
                        }

                        // SAFETY: Collect ALL employee emails

                        var toEmails = g.Select(x => x.Email)
                                        .Where(e => !string.IsNullOrWhiteSpace(e))
                                        .Select(e => e.Trim())
                                        .Distinct()
                                        .ToList();

                        if (!toEmails.Any())
                        {
                            AppLogger.Warn($"[PeriodReminder] Skipped: No valid employee emails for Manager={managerEmail}");
                            continue;
                        }

                        // BUILD CC LIST (Config CC + Manager Email)

                        var ccEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        // From email configuration
                        if (!string.IsNullOrWhiteSpace(cfg.CcAddress))
                        {
                            foreach (var c in cfg.CcAddress
                                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                            {
                                ccEmails.Add(c);
                            }
                        }

                        // Add manager email
                        if (!string.IsNullOrWhiteSpace(managerEmail))
                        {
                            ccEmails.Add(managerEmail);
                        }

                        // SUBJECT (dynamic month and year)

                        string subject = cfg.Subject
                            .Replace("{{FromMonth}}", req.FromDate.ToString("MMMM"))
                            .Replace("{{FromYear}}", req.FromDate.Year.ToString());

                        if (string.IsNullOrWhiteSpace(subject))
                            subject = "Attendance Regularization Reminder";

                        // EMAIL BODY

                        string html = cfg.Body
                            .Replace("{{FromDate}}", req.FromDate.ToString("dd-MMM-yyyy"))
                            .Replace("{{ToDate}}", req.ToDate.ToString("dd-MMM-yyyy"))
                            .Replace("{{PortalUrl}}", _portalBaseUrl ?? "");

                        // TRY/CATCH for safe email sending

                        try
                        {
                            AppLogger.Info($"[PeriodReminder] Preparing email → ManagerId={g.Key.ReportingTo} ManagerEmail={managerEmail} | EmployeesToEmail={string.Join(",", toEmails)} EmployeesCount={toEmails.Count} Subject='{subject}'");

                            await _mailer.SendEmail(
                                primaryToEmail: string.Join(",", toEmails),   // ⭐ all employees
                                subject: subject,
                                bodyHtml: html,
                                toFromConfig: cfg.ToAddress,
                                ccFromConfig: string.Join(",", ccEmails),     // ⭐ manager in CC
                                bccFromConfig: cfg.BccAddress,
                                fromAddress: cfg.FromAddress,
                                fromName: cfg.FromName,
                                ct: ct
                            );

                            AppLogger.Info(
                                $"[PeriodReminder] Email sent → Manager CC={managerEmail} | EmployeesToEmail={string.Join(",", toEmails)} | Employees To={toEmails.Count} | ManagerId={g.Key.ReportingTo}"
                            );
                        }
                        catch (Exception ex)
                        {
                            // DO NOT STOP PROCESS — Just log and continue
                            AppLogger.Error(
                                $"[PeriodReminder] FAILED sending email → Manager={managerEmail} | Employees={toEmails.Count} | Error={ex.Message}",
                                ex
                            );

                            // Continue to next manager group
                            continue;
                        }
                    }
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    AppLogger.Warn("[PeriodReminder] Execution cancelled by token.");
                    throw;
                }
                catch (Exception ex)
                {
                    AppLogger.Error("[PeriodReminder] Unexpected error during execution.", ex);
                    throw;
                }
            }
        }
    }
    public static class RegularizationRangeProcessor
    {
        public static List<PendingRegularizationRowDto> BuildRangePendingList(
            List<RawAttendanceBundle> raw,
            RegularizationReminderFilterDto req)
        {
            var result = new List<PendingRegularizationRowDto>();

            foreach (var r in raw)
            {
                // Apply filters
                if (req.UserId.HasValue && r.User.UserId != req.UserId) continue;
                if (req.DepartmentId.HasValue && r.User.DepartmentId != req.DepartmentId) continue;
                if (req.TeamId.HasValue && r.User.TeamId != req.TeamId) continue;

                PendingRegularizationRowDto? row = RegularizationRulesEvaluator.Evaluate(r);
                if (row != null) result.Add(row);
            }

            return result;
        }
    }
    public static class RegularizationRulesEvaluator
    {
        public static PendingRegularizationRowDto? Evaluate(RawAttendanceBundle r)
        {
            AppLogger.Info($"[RegularizationRulesEvaluator] Evaluating regularization for UserId={r.User.UserId} | Date={r.Attendance?.AttendanceDate} | AttendanceStatus={r.Attendance?.AttendanceStatusCode}");
            // Skip non-working or already processed cases
            if (r.Attendance == null ||
                r.ExistingRegularization != null ||
                r.Attendance.AttendanceStatus.IsHoliday ||
                r.Attendance.AttendanceStatus.IsWeekOff ||
                r.Attendance.AttendanceStatus.IsLeave ||
                r.Attendance.AttendanceStatus.IsWfh)
            {
                AppLogger.Info($"[RegularizationRulesEvaluator] No regularization needed due to non-working day or existing regularization.");
                return null;
            }

            if (r.Attendance.IsFreezed)
            {
                AppLogger.Info($"[RegularizationRulesEvaluator] Attendance status is Freezed. No regularization needed.");
                return null;
            }

            // Read half-day statuses (SOURCE OF TRUTH)
            bool firstHalfAbsent =
                r.Attendance.FirstHalfStatus?.IsAbsent == true;

            AppLogger.Info($"[RegularizationRulesEvaluator] First Half Absent: {firstHalfAbsent}");

            bool secondHalfAbsent =
                r.Attendance.SecondHalfStatus?.IsAbsent == true;

            AppLogger.Info($"[RegularizationRulesEvaluator] Second Half Absent: {secondHalfAbsent}");

            // If neither half is absent → no regularization needed
            if (!firstHalfAbsent && !secondHalfAbsent)
                return null;

            AppLogger.Info($"[RegularizationRulesEvaluator] Regularization needed FIRSTHALF:{firstHalfAbsent}, SECONDHALF: {secondHalfAbsent} USERID: {r.User.UserId} USERNAME: {r.User.UserName} DATE: {r.Attendance?.AttendanceDate} STATUS: {r.Attendance?.AttendanceStatus}");

            // Build reason
            string reason =
                firstHalfAbsent && secondHalfAbsent
                    ? "Absent for full day"
                    : firstHalfAbsent
                        ? "Absent for first half"
                        : "Absent for second half";

            AppLogger.Info($"[RegularizationRulesEvaluator] Regularization needed. Reason: {reason}");
            return Build(r, reason);
        }

        private static PendingRegularizationRowDto Build(RawAttendanceBundle r, string reason)
        {
            // When no attendance record exists, use the date from the bundle
            var attDate = r.Attendance?.AttendanceDate ?? r.AttendanceDate;

            return new PendingRegularizationRowDto
            {
                UserId = r.User.UserId,
                CompanyId = r.User.CompanyId,
                BranchId = r.User.BranchId,
                UserName = r.User.UserName,
                Email = r.User.Email,
                AttendanceDate = attDate,
                CheckIn = r.Attendance?.CheckInTime?.ToString("HH:mm") ?? "",
                CheckOut = r.Attendance?.CheckOutTime?.ToString("HH:mm") ?? "",
                Reason = reason
            };
        }
    }

}

