using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.BackgroundService
{
    /// <summary>
    /// Sends daily reminder at configured time (default 09:00) for yesterday’s pending regularization.
    /// - Uses email template from DB (module=Attendance, template=DailyRegularizationReminder)
    /// - Skips users where yesterday was holiday/weekoff/approved leave/not joined yet
    /// - Groups rows per user and sends one email per user
    /// </summary>
    public sealed class DailyRegularizationReminderService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _runAtLocalTime;
        private readonly string? _timeZoneId;

        public DailyRegularizationReminderService(IServiceScopeFactory scopeFactory, IConfiguration config)
        {
            _scopeFactory = scopeFactory;

            // config: DailyReminder:Hour, Minute, TimeZoneId (optional)
            var hour = config.GetValue<int?>("DailyReminder:Hour") ?? 17;
            var minute = config.GetValue<int?>("DailyReminder:Minute") ?? 0;
            _timeZoneId = config.GetValue<string>("DailyReminder:TimeZoneId"); 
            _runAtLocalTime = new TimeSpan(hour, minute, 0);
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
                    AppLogger.Info($"[Scheduler] Next daily reminder at {next:dd-MMM-yyyy HH:mm}");
                    await Task.Delay(next - now, stoppingToken);

                    await RunOnceAsync(stoppingToken);
                }
                catch (TaskCanceledException) { /* service stopping */ }
                catch (Exception ex)
                {
                    AppLogger.Error("[Scheduler] DailyRegularizationReminderService loop error", ex);
                }
            }
        }

        private DateTime NowLocal()
        {
            if (string.IsNullOrWhiteSpace(_timeZoneId)) return DateTime.Now;
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById(_timeZoneId!);
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
            }
            catch { return DateTime.Now; }
        }

        private static DateTime NextRun(DateTime fromLocal, TimeSpan at)
        {
            var target = fromLocal.Date.Add(at);
            return (fromLocal <= target) ? target : target.AddDays(1);
        }

        private async Task RunOnceAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();

            var regRepo = scope.ServiceProvider.GetRequiredService<IAttendanceRegularizationRepository>();
            var config = scope.ServiceProvider.GetRequiredService<CurrentUserAccessor>();
            var mailer = scope.ServiceProvider.GetRequiredService<IEmailSender>();

            // “Yesterday” in the chosen scheduler timezone
            var localNow = NowLocal();
            var yesterday = DateOnly.FromDateTime(localNow.AddDays(-1));

            AppLogger.Info($"[Scheduler] Daily reminder for date {yesterday:dd-MMM-yyyy}");

            // Bulk fetch pending rows for yesterday (already excludes WOs/holidays/leaves)
            var pending = await regRepo.GetUsersPendingRegularizationForDateAsync(yesterday, ct);
            if (pending.Count == 0)
            {
                AppLogger.Info("[Scheduler] No pending regularization for yesterday.");
                return;
            }

            // Group rows by user and send one mail/user
            var grouped = pending.GroupBy(x => new { x.UserId, x.UserName, x.Email, x.CompanyId, x.BranchId }).ToList();

            foreach (var g in grouped)
            {
                try
                {
                    // Load email template (from DB) for this company/branch
                    var cfg = await config.GetEmailConfigurationAsync(
                        module: ModuleConstants.Attendance,
                        subModule: ModuleConstants.DailyRegularizationReminder,
                        companyId: g.Key.CompanyId,
                        branchId: g.Key.BranchId,
                        ct: ct);

                    if (cfg == null)
                    {
                        AppLogger.Warn($"[Scheduler] Email template missing (Attendance/DailyRegularizationReminder) for Company={g.Key.CompanyId}, Branch={g.Key.BranchId}");
                        continue;
                    }

                    var html = BuildHtml(cfg.Body, g.Key.UserName!, yesterday, g.ToList());
                    await mailer.SendEmail(
                        primaryToEmail: g.Key.Email!,
                        subject: cfg.Subject,
                        bodyHtml: html,
                        toFromConfig: cfg.ToAddress,
                        ccFromConfig: cfg.CcAddress,
                        bccFromConfig: cfg.BccAddress,
                        ct: ct);

                    AppLogger.Info($"[Scheduler] Daily reminder sent to {g.Key.Email}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[Scheduler] Failed sending daily reminder to {g.Key.Email}", ex);
                }
            }
        }

        private static string BuildHtml(string templateBodyFromDb, string userName, DateOnly rosterDate, List<PendingRegularizationRowDto> rows)
        {
            var sb = new StringBuilder();
            foreach (var r in rows)
            {
                sb.Append($@"
<tr style='text-align:center;'>
  <td style='border:1px solid #ccc;'>{r.AttendanceDate:dd-MMM-yyyy}</td>
  <td style='border:1px solid #ccc;'>{r.CheckIn ?? ""}</td>
  <td style='border:1px solid #ccc;'>{r.CheckOut ?? ""}</td>
  <td style='border:1px solid #ccc;'>{r.Reason ?? "Check in and Check out is missing"}</td>
</tr>");
            }

            return templateBodyFromDb
                .Replace("{{UserName}}", userName ?? string.Empty)
                .Replace("{{RosterDate}}", rosterDate.ToString("dd-MMM-yyyy"))
                .Replace("{{RegularizationRows}}", sb.ToString())
                .Replace("{{PortalUrl}}", "{{PortalUrl}}")           
                .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString());
        }
    }
}
