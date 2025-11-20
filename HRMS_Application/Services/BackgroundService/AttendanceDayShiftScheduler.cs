using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS_Application.Services.BackgroundService
{
    /// <summary>
    /// Day Shift Attendance Recalculation Scheduler
    /// - Runs daily at a configurable time (default: 00:00 AM)
    /// - Triggers recalculation for yesterday
    /// - Uses timezone-aware scheduling
    /// - Includes audit logs for Start, Complete, and Error
    /// </summary>
    public sealed class AttendanceDayShiftScheduler : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _runAtLocalTime;
        private readonly string? _timeZoneId;

        public AttendanceDayShiftScheduler(IServiceScopeFactory scopeFactory, IConfiguration config)
        {
            _scopeFactory = scopeFactory;

            var hour = config.GetValue<int?>("DayShiftScheduler:Hour") ?? 0;
            var minute = config.GetValue<int?>("DayShiftScheduler:Minute") ?? 0;
            _timeZoneId = config.GetValue<string>("DayShiftScheduler:TimeZoneId");

            _runAtLocalTime = new TimeSpan(hour, minute, 0);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            AppLogger.Info("[Scheduler] AttendanceDayShiftScheduler started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = NowLocal();
                    var next = NextRun(now, _runAtLocalTime);

                    AppLogger.Info($"[Scheduler-DayShift] Next run scheduled for {next:dd-MMM-yyyy HH:mm}");

                    await Task.Delay(next - now, stoppingToken);

                    await RunOnceAsync(stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    // normal exit
                }
                catch (Exception ex)
                {
                    AppLogger.Error("[Scheduler-DayShift] Loop crashed", ex);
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

        private async Task RunOnceAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var punchService = scope.ServiceProvider.GetRequiredService<IAttendancePunchService>();
            var audit = scope.ServiceProvider.GetRequiredService<IAuditRepository>();

            var localNow = NowLocal();
            var yesterday = DateOnly.FromDateTime(localNow.AddDays(-1));
            var jobId = Guid.NewGuid();
            var startedAt = DateTime.UtcNow;

            AppLogger.Info($"[Scheduler-DayShift] Running recalculation for {yesterday:dd-MMM-yyyy}");

            // ------------ AUDIT START -----------------
            await audit.AddAsync(
                "AttendanceScheduler",
                jobId.ToString(),
                null,
                new { Scheduler = "DayShift", Date = yesterday },
                "[DAYSHIFT_START]",
                1,
                ct
            );

            try
            {
                await punchService.RecalculateAttendanceForDayShiftAsync(yesterday, ct);

                // ------------ AUDIT COMPLETE -----------------
                await audit.AddAsync(
                    "AttendanceScheduler",
                    jobId.ToString(),
                    null,
                    new
                    {
                        CompletedAt = DateTime.UtcNow,
                        DurationSeconds = (DateTime.UtcNow - startedAt).TotalSeconds,
                        Date = yesterday
                    },
                    "[DAYSHIFT_COMPLETE]",
                    1,
                    ct
                );

                AppLogger.Info($"[Scheduler-DayShift] Completed for {yesterday:dd-MMM-yyyy}");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Scheduler-DayShift] ERROR: {ex.Message}", ex);

                await audit.AddAsync(
                    "AttendanceScheduler",
                    jobId.ToString(),
                    null,
                    new { Error = ex.Message, Date = yesterday },
                    "[DAYSHIFT_ERROR]",
                    1,
                    ct
                );
            }
        }
    }
}
