using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Scheduler;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Email;
using HRMS_Worker.Utilities;
using System.Text;

namespace HRMS_Worker.Services;

/// <summary>
/// Business logic for sending daily attendance regularization reminders.
/// Handles fetching pending regularizations, sending emails and notifications.
/// This service is specific to the worker context and uses WorkerCurrentUserAccessor.
/// </summary>
public sealed class AttendanceRegularizationReminderService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string? _portalBaseUrl;

    public AttendanceRegularizationReminderService(
        IServiceScopeFactory scopeFactory,
        IConfiguration config)
    {
        _scopeFactory = scopeFactory;
        _portalBaseUrl = config.GetValue<string>("Portal:BaseUrl")
                       ?? config.GetValue<string>("PasswordReset:BaseUrl");
    }

    /// <summary>
    /// Executes the daily reminder process for a specific date.
    /// </summary>
    public async Task RunDailyReminderAsync(DateOnly date, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var attendanceService = scope.ServiceProvider.GetRequiredService<IAttendanceRegularizationService>();

        AppLogger.Info($"[ReminderService] Running daily reminder for {date:dd-MMM-yyyy}");

        var pending = await attendanceService.BuildRegularizationListForDateAsync(date, ct);
        await SendReminderForPendingRows(pending, date, scope, ct);
    }

    /// <summary>
    /// Executes filtered reminder process for a date range with optional filters.
    /// </summary>
    public async Task RunFilteredReminderAsync(RegularizationReminderFilterDto req, CancellationToken ct)
    {
        for (var d = req.FromDate; d <= req.ToDate; d = d.AddDays(1))
        {
            await RunOnceFilteredAsync(d, req, ct);
        }
    }

    private async Task RunOnceFilteredAsync(DateOnly date, RegularizationReminderFilterDto req, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var attendanceService = scope.ServiceProvider.GetRequiredService<IAttendanceRegularizationService>();

        var pending = await attendanceService.BuildRegularizationListForDateAsync(date, ct);

        // Apply filters
        if (req.UserId.HasValue)
            pending = pending.Where(x => x.UserId == req.UserId).ToList();

        if (req.DepartmentId.HasValue)
            pending = pending.Where(x => x.DepartmentId == req.DepartmentId).ToList();

        if (req.TeamId.HasValue)
            pending = pending.Where(x => x.TeamId == req.TeamId).ToList();

        if (!pending.Any())
        {
            AppLogger.Info($"[ReminderService] No pending rows after filter for {date}");
            return;
        }

        await SendReminderForPendingRows(pending, date, scope, ct);
    }

    private async Task SendReminderForPendingRows(
        List<PendingRegularizationRowDto> pending,
        DateOnly date,
        IServiceScope scope,
        CancellationToken ct)
    {
        var userAccessor = scope.ServiceProvider.GetRequiredService<WorkerCurrentUserAccessor>();
        var mailer = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var audit = scope.ServiceProvider.GetRequiredService<IAuditRepository>();
        var notifConfigService = scope.ServiceProvider.GetRequiredService<INotificationConfigurationService>();
        var notification = scope.ServiceProvider.GetRequiredService<INotificationService>();

        var jobId = Guid.NewGuid();
        var startedAt = DateTime.UtcNow;

        AppLogger.Info($"[ReminderService] Sending reminders for {date:dd-MMM-yyyy}. Pending rows: {pending.Count}");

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

        var grouped = pending.GroupBy(x => new { x.UserId, x.UserName, x.Email, x.CompanyId, x.BranchId }).ToList();

        foreach (var g in grouped)
        {
            try
            {
                var cfg = await userAccessor.GetEmailConfigurationAsync(
                    g.Key.CompanyId,
                    g.Key.BranchId,
                    ModuleConstants.Attendance,
                    ModuleConstants.DailyRegularizationReminder,
                    ct);

                if (cfg == null)
                {
                    failed++;
                    AppLogger.Warn($"[ReminderService] Missing email template for Company={g.Key.CompanyId}, Branch={g.Key.BranchId}");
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

                var notifCfgList = await notifConfigService.GetByCompanyModuleAsync(
                    g.Key.CompanyId,
                    g.Key.BranchId,
                    ModuleConstants.Attendance,
                    ModuleConstants.DailyRegularizationReminder,
                    ct);

                var notifCfg = notifCfgList.FirstOrDefault();
                string notifTitle = notifCfg?.Title ?? "Pending Attendance Regularization";
                string notifMessage = notifCfg?.Description ?? $"You have pending attendance regularization for {date:dd-MMM-yyyy}. Please submit.";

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

                AppLogger.Info($"[ReminderService] Reminder sent successfully to {g.Key.Email}");
            }
            catch (Exception ex)
            {
                failed++;
                AppLogger.Error($"[ReminderService] Failed sending reminder to {g.Key.Email}", ex);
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
