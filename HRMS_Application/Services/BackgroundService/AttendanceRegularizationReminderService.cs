using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Email;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Models.DTOs.Scheduler;

namespace HRMS_Application.Services.BackgroundService
{
    /// <summary>
    /// Daily reminder scheduler for pending regularization.
    /// - Runs daily at configured time (default: 09:00 AM)
    /// - Skips holidays, week-offs, approved leaves, not-joined employees
    /// - Fetches email template dynamically from DB
    /// - Sends one email per user
    /// - Logs and audits all runs and emails
    /// </summary>
    public sealed class DailyRegularizationReminderService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _runAtLocalTime;
        private readonly string? _timeZoneId;
        private readonly string? _portalBaseUrl;

        public DailyRegularizationReminderService(IServiceScopeFactory scopeFactory, IConfiguration config)
        {
            _scopeFactory = scopeFactory;

            var hour = config.GetValue<int?>("DailyReminder:Hour") ?? 9;
            var minute = config.GetValue<int?>("DailyReminder:Minute") ?? 0;
            _timeZoneId = config.GetValue<string>("DailyReminder:TimeZoneId");
            _runAtLocalTime = new TimeSpan(hour, minute, 0);

            _portalBaseUrl = config.GetValue<string>("Portal:BaseUrl")
                           ?? config.GetValue<string>("PasswordReset:BaseUrl");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            AppLogger.Info("[Scheduler] DailyRegularizationReminderService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = NowLocal();
                    var next = NextRun(now, _runAtLocalTime);
                    AppLogger.Info($"[Scheduler] Next daily reminder scheduled for {next:dd-MMM-yyyy HH:mm}");
                    await Task.Delay(next - now, stoppingToken);

                    await RunOnceAsync(stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    // Service stopping
                }
                catch (Exception ex)
                {
                    AppLogger.Error("[Scheduler] Unexpected error in loop", ex);
                }
            }
        }

        private DateTime NowLocal()
        {
            if (string.IsNullOrWhiteSpace(_timeZoneId))
                return DateTime.Now;

            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById(_timeZoneId!);
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
            }
            catch
            {
                return DateTime.Now;
            }
        }

        private static DateTime NextRun(DateTime fromLocal, TimeSpan at)
        {
            var target = fromLocal.Date.Add(at);
            return fromLocal <= target ? target : target.AddDays(1);
        }

        public async Task RunFilteredForApiInvocation(RegularizationReminderFilterDto req, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            for (var d = req.FromDate; d <= req.ToDate; d = d.AddDays(1))
            {
                if (d >= today)
                {
                    AppLogger.Info(
                        $"[Recalc][SKIP] Non-past date | User={req.UserId} Date={d}");
                    continue;
                }
                await RunOnceFilteredAsync(d, req, ct);
            }
        }
        private async Task RunOnceFilteredAsync(DateOnly date, RegularizationReminderFilterDto req, CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var attendanceService = scope.ServiceProvider.GetRequiredService<IAttendanceRegularizationService>();

            // Load all pending rows for that date
            var pending = await attendanceService.BuildRegularizationListForDateAsync(date, ct);

            // --- APPLY FILTERS ---
            if (req.UserId.HasValue)
                pending = pending.Where(x => x.UserId == req.UserId).ToList();

            if (req.DepartmentId.HasValue)
                pending = pending.Where(x => x.DepartmentId == req.DepartmentId).ToList();

            if (req.TeamId.HasValue)
                pending = pending.Where(x => x.TeamId == req.TeamId).ToList();

            if (!pending.Any())
            {
                AppLogger.Info($"[Filtered Reminder] No pending rows after filter for {date}");
                return;
            }

            // Reuse existing mail + notification sending logic
            await SendReminderForPendingRows(pending, date, scope, ct);
        }

        private async Task RunOnceAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();

            var localNow = NowLocal();
            var yesterday = DateOnly.FromDateTime(localNow.AddDays(-1));

            AppLogger.Info($"[Scheduler] Running daily reminder for {yesterday:dd-MMM-yyyy}");

            var attendanceService = scope.ServiceProvider.GetRequiredService<IAttendanceRegularizationService>();

            var pending = await attendanceService.BuildRegularizationListForDateAsync(yesterday, ct);

            await SendReminderForPendingRows(pending, yesterday, scope, ct);
        }

        /// <summary>
        /// Public method to manually execute the daily reminder from Worker Service.
        /// Processes reminders for yesterday's date.
        /// </summary>
        public async Task RunDailyReminderAsync(CancellationToken ct)
        {
            await RunOnceAsync(ct);
        }

        private async Task SendReminderForPendingRows(
                List<PendingRegularizationRowDto> pending,
                DateOnly date,
                IServiceScope scope,
                CancellationToken ct)
        {
            var me = scope.ServiceProvider.GetRequiredService<CurrentUserAccessor>();
            var mailer = scope.ServiceProvider.GetRequiredService<IEmailSender>();
            var audit = scope.ServiceProvider.GetRequiredService<IAuditRepository>();
            var notifConfigService = scope.ServiceProvider.GetRequiredService<INotificationConfigurationService>();
            var notification = scope.ServiceProvider.GetRequiredService<INotificationService>();

            var jobId = Guid.NewGuid();
            var startedAt = DateTime.UtcNow;

            AppLogger.Info($"[Scheduler] Sending reminders for {date:dd-MMM-yyyy}. Pending rows: {pending.Count}");

            if (pending.Count == 0)
            {
                await audit.AddAsync(
                    "AttendanceRegularizationScheduler",
                    jobId.ToString(),
                    null,
                    new { Message = "No pending regularization", Date = date },
                    "[DAILY_REMINDER_COMPLETE]",
                    1,
                    ct);
                return;
            }

            int success = 0, failed = 0;

            // Group pending rows by user
            var grouped = pending.GroupBy(x => new { x.UserId, x.UserName, x.Email, x.CompanyId, x.BranchId }).ToList();

            foreach (var g in grouped)
            {
                try
                {
                    var cfg = await me.GetEmailConfigurationAsync(
                        g.Key.CompanyId,
                        g.Key.BranchId,
                        ModuleConstants.Attendance,
                        ModuleConstants.DailyRegularizationReminder,
                        ct);

                    if (cfg == null)
                    {
                        failed++;
                        AppLogger.Warn($"[Scheduler] Missing email template for Company={g.Key.CompanyId}, Branch={g.Key.BranchId}");
                        await audit.AddAsync(
                            "AttendanceRegularizationScheduler",
                            jobId.ToString(),
                            null,
                            new { g.Key.UserId, g.Key.Email, Reason = "Missing email template" },
                            "[EMAIL_SKIPPED]",
                            1,
                            ct);

                        continue;
                    }

                    var rows = g.ToList();
                    var html = BuildHtml(cfg.Body, g.Key.UserName!, date, rows, _portalBaseUrl);

                    // Send EMAIL
                    await mailer.SendEmail(
                        primaryToEmail: g.Key.Email!,
                        subject: cfg.Subject,
                        bodyHtml: html,
                        toFromConfig: cfg.ToAddress,
                        ccFromConfig: cfg.CcAddress,
                        bccFromConfig: cfg.BccAddress,
                        fromAddress: cfg.FromAddress,
                        fromName: cfg.FromName,
                        ct: ct);

                    success++;

                    await audit.AddAsync(
                        "AttendanceRegularizationScheduler",
                        jobId.ToString(),
                        null,
                        new
                        {
                            g.Key.UserId,
                            g.Key.Email,
                            Template = cfg.Subject,
                            Date = date,
                            Rows = rows.Count
                        },
                        "[EMAIL_SENT]",
                        1,
                        ct);

                    // Fetch notification config
                    var notifCfgList = await notifConfigService.GetByCompanyModuleAsync(
                        g.Key.CompanyId,
                        g.Key.BranchId,
                        ModuleConstants.Attendance,
                        ModuleConstants.DailyRegularizationReminder,
                        ct);

                    var notifCfg = notifCfgList.FirstOrDefault();

                    string notifTitle = notifCfg?.Title
                                        ?? "Pending Attendance Regularization";

                    string notifMessage = notifCfg?.Description
                                          ?? $"You have pending attendance regularization for {date:dd-MMM-yyyy}. Please submit.";

                    // Send IN-APP notification
                    await notification.SendNotificationAsync(
                        g.Key.UserId,
                        g.Key.CompanyId,
                        g.Key.BranchId,
                        1,
                        notifTitle,
                        notifMessage,
                        notifCfg?.Action ?? NotificationActions.REGULARIZATION_VIEW,
                        date.ToString(),
                        ct);

                    await audit.AddAsync(
                        "AttendanceRegularizationScheduler",
                        jobId.ToString(),
                        null,
                        new
                        {
                            g.Key.UserId,
                            g.Key.Email,
                            Title = notifTitle,
                            Message = notifMessage
                        },
                        "[NOTIFICATION_SENT]",
                        1,
                        ct);

                    AppLogger.Info($"[Scheduler] Reminder sent successfully to {g.Key.Email}");
                }
                catch (Exception ex)
                {
                    failed++;

                    AppLogger.Error($"[Scheduler] Failed sending reminder to {g.Key.Email}", ex);

                    await audit.AddAsync(
                        "AttendanceRegularizationScheduler",
                        jobId.ToString(),
                        null,
                        new { g.Key.UserId, g.Key.Email, Error = ex.Message },
                        "[EMAIL_FAILED]",
                        1,
                        ct);
                }
            }

            // Summary
            await audit.AddAsync(
                "AttendanceRegularizationScheduler",
                jobId.ToString(),
                null,
                new
                {
                    CompletedAt = DateTime.UtcNow,
                    Success = success,
                    Failed = failed,
                    DurationSeconds = (DateTime.UtcNow - startedAt).TotalSeconds
                },
                "[DAILY_REMINDER_COMPLETE]",
                1,
                ct);
        }

        private static string BuildHtml(
            string templateBodyFromDb,
            string userName,
            DateOnly date,
            List<PendingRegularizationRowDto> rows,
            string? portalBaseUrl)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var sb = new StringBuilder();

            foreach (var r in rows)
            {
                string? checkInIst = null;
                string? checkOutIst = null;

                // Convert string (UTC) → DateTime → IST
                if (!string.IsNullOrWhiteSpace(r.CheckIn))
                {
                    if (DateTime.TryParse(r.CheckIn, out var checkInUtc))
                    {
                        var checkInTime = DateTime.SpecifyKind(checkInUtc, DateTimeKind.Utc);
                        checkInIst = TimeZoneInfo.ConvertTimeFromUtc(checkInTime, istZone)
                                                 .ToString("hh:mm tt");
                    }
                }

                if (!string.IsNullOrWhiteSpace(r.CheckOut))
                {
                    if (DateTime.TryParse(r.CheckOut, out var checkOutUtc))
                    {
                        var checkOutTime = DateTime.SpecifyKind(checkOutUtc, DateTimeKind.Utc);
                        checkOutIst = TimeZoneInfo.ConvertTimeFromUtc(checkOutTime, istZone)
                                                  .ToString("hh:mm tt");
                    }
                }

                sb.Append($@"
                            <tr style='text-align:center;'>
                              <td style='border:1px solid #ccc;'>{r.AttendanceDate:dd-MMM-yyyy}</td>
                              <td style='border:1px solid #ccc;'>{checkInIst ?? ""}</td>
                              <td style='border:1px solid #ccc;'>{checkOutIst ?? ""}</td>
                              <td style='border:1px solid #ccc;'>{r.Reason ?? "Missing Check In/Out"}</td>
                            </tr>");
            }

            return templateBodyFromDb
                .Replace("{{UserName}}", userName)
                .Replace("{{RosterDate}}", date.ToString("dd-MMM-yyyy"))
                .Replace("{{RegularizationRows}}", sb.ToString())
                .Replace("{{PortalUrl}}", portalBaseUrl ?? string.Empty)
                .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString());
        }
    }
}
