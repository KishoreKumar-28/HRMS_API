using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS_Application.Services.BackgroundService
{
    /// <summary>
    /// Unified Attendance Recalculation Scheduler
    /// - Runs daily at configured time (default: 08:00 AM)
    /// - Recalculates attendance for BOTH:
    ///     1) Day-shift users of yesterday
    ///     2) Night-shift users of yesterday
    /// - Timezone aware
    /// - Full audit logging (Start, DayShift, NightShift, Complete)
    /// </summary>
    public sealed class AttendanceUnifiedScheduler : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _runAtLocalTime;
        private readonly string? _timeZoneId;

        public AttendanceUnifiedScheduler(IServiceScopeFactory scopeFactory, IConfiguration config)
        {
            _scopeFactory = scopeFactory;

            // default schedule: run at 8 AM
            var hour = config.GetValue<int?>("UnifiedAttendanceScheduler:Hour") ?? 8;
            var min = config.GetValue<int?>("UnifiedAttendanceScheduler:Minute") ?? 0;

            _timeZoneId = config.GetValue<string>("UnifiedAttendanceScheduler:TimeZoneId");
            _runAtLocalTime = new TimeSpan(hour, min, 0);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            AppLogger.Info("[Scheduler] AttendanceUnifiedScheduler started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = NowLocal();
                    var next = NextRun(now, _runAtLocalTime);

                    AppLogger.Info($"[Scheduler] Next run at {next:dd-MMM-yyyy HH:mm}");

                    await Task.Delay(next - now, stoppingToken);

                    await RunOnceAsync(stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    // graceful stop
                }
                catch (Exception ex)
                {
                    AppLogger.Error("[Scheduler] Loop crashed", ex);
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

        private static DateTime NextRun(DateTime now, TimeSpan at)
        {
            var target = now.Date.Add(at);
            return now <= target ? target : target.AddDays(1);
        }
        // manual execution wrapper
        public Task RunOnceForApiInvocation(CancellationToken ct)
        {
            return RunOnceAsync(ct); 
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

            AppLogger.Info($"[AttendanceScheduler] Started for {yesterday:dd-MMM-yyyy}");

            // ---------- AUDIT JOB START ----------
            await audit.AddAsync(
                "AttendanceScheduler",
                jobId.ToString(),
                null,
                new { Date = yesterday },
                "[ATTENDANCE_SCHEDULER_START]",
                1,
                ct
            );

            // 1. DAY SHIFT RECALCULATION
            try
            {
                AppLogger.Info("[AttendanceScheduler] Running DAY SHIFT recalculation...");
                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday }, "[DAYSHIFT_START]", 1, ct);

                await punchService.RecalculateAttendanceForDayShiftAsync(yesterday, ct);

                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday }, "[DAYSHIFT_COMPLETE]", 1, ct);

                AppLogger.Info("[AttendanceScheduler] DAY SHIFT completed.");
            }
            catch (Exception ex)
            {
                AppLogger.Error("[AttendanceScheduler] DAY SHIFT ERROR", ex);
                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday, Error = ex.Message }, "[DAYSHIFT_ERROR]", 1, ct);
            }

            // 2. NIGHT SHIFT RECALCULATION
            try
            {
                AppLogger.Info("[   ] Running NIGHT SHIFT recalculation...");
                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday }, "[NIGHTSHIFT_START]", 1, ct);

                await punchService.RecalculateAttendanceForNightShiftAsync(yesterday, ct);

                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday }, "[NIGHTSHIFT_COMPLETE]", 1, ct);

                AppLogger.Info("[AttendanceScheduler] NIGHT SHIFT completed.");
            }
            catch (Exception ex)
            {
                AppLogger.Error("[AttendanceScheduler] NIGHT SHIFT ERROR", ex);
                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday, Error = ex.Message }, "[NIGHTSHIFT_ERROR]", 1, ct);
            }

            // ---------- AUDIT JOB COMPLETE ----------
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
                "[ATTENDANCE_SCHEDULER_COMPLETE]",
                1,
                ct
            );

            AppLogger.Info($"[AttendanceScheduler] FINISHED for {yesterday:dd-MMM-yyyy}");
        }
    }
}
