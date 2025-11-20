using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS_Application.Services.BackgroundService
{
    /// <summary>
    /// Night Shift Attendance Recalculation Scheduler
    /// - Runs daily at a configurable time (default: 12:00 PM)
    /// - Processes yesterday (cross-midnight shift)
    /// - Timezone aware
    /// - Audits Start, Complete, and Error events
    /// </summary>
    public sealed class AttendanceNightShiftScheduler : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _runAtLocalTime;
        private readonly string? _timeZoneId;

        public AttendanceNightShiftScheduler(IServiceScopeFactory scopeFactory, IConfiguration config)
        {
            _scopeFactory = scopeFactory;

            var hour = config.GetValue<int?>("NightShiftScheduler:Hour") ?? 12;     // Default 12 PM
            var minute = config.GetValue<int?>("NightShiftScheduler:Minute") ?? 0; // Default :00
            _timeZoneId = config.GetValue<string>("NightShiftScheduler:TimeZoneId");

            _runAtLocalTime = new TimeSpan(hour, minute, 0);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            AppLogger.Info("[Scheduler] AttendanceNightShiftScheduler started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = NowLocal();
                    var next = NextRun(now, _runAtLocalTime);

                    AppLogger.Info($"[Scheduler-NightShift] Next run scheduled at {next:dd-MMM-yyyy HH:mm}");

                    await Task.Delay(next - now, stoppingToken);
                    await RunOnceAsync(stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    // service stopping
                }
                catch (Exception ex)
                {
                    AppLogger.Error("[Scheduler-NightShift] Unexpected error in loop", ex);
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

            AppLogger.Info($"[Scheduler-NightShift] Running recalculation for {yesterday:dd-MMM-yyyy}");

            // ---------- AUDIT START ----------
            await audit.AddAsync(
                "AttendanceScheduler",
                jobId.ToString(),
                null,
                new { Scheduler = "NightShift", Date = yesterday },
                "[NIGHTSHIFT_START]",
                1,
                ct
            );

            try
            {
                // Run recalculation for cross-midnight shift
                await punchService.RecalculateAttendanceForNightShiftAsync(yesterday, ct);

                // ---------- AUDIT COMPLETE ----------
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
                    "[NIGHTSHIFT_COMPLETE]",
                    1,
                    ct
                );

                AppLogger.Info($"[Scheduler-NightShift] Completed successfully for {yesterday:dd-MMM-yyyy}");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Scheduler-NightShift] ERROR: {ex.Message}", ex);

                await audit.AddAsync(
                    "AttendanceScheduler",
                    jobId.ToString(),
                    null,
                    new { Error = ex.Message, Date = yesterday },
                    "[NIGHTSHIFT_ERROR]",
                    1,
                    ct
                );
            }
        }
    }
}
