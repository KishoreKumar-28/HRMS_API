using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS_Application.Services.BackgroundService
{
    public class AttendanceNightShiftScheduler : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceProvider _services;

        public AttendanceNightShiftScheduler(IServiceProvider services)
        {
            _services = services;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;

                // Next run at 12 PM (noon)
                var nextRun = now.Date.AddHours(12);
                if (nextRun < now)
                    nextRun = nextRun.AddDays(1);

                var delay = nextRun - now;
                await Task.Delay(delay, stoppingToken);

                var jobId = Guid.NewGuid();
                var startedAt = DateTime.UtcNow;
                var yesterday = DateOnly.FromDateTime(DateTime.Now.AddDays(-1));

                try
                {
                    using var scope = _services.CreateScope();
                    var punchService = scope.ServiceProvider.GetRequiredService<IAttendancePunchService>();
                    var audit = scope.ServiceProvider.GetRequiredService<IAuditRepository>();

                    AppLogger.Info($"[Scheduler-NightShift] Running for cross-midnight date: {yesterday}");

                    // ---------- AUDIT START ----------
                    await audit.AddAsync(
                        "AttendanceScheduler",
                        jobId.ToString(),
                        null,
                        new { Scheduler = "NightShift", Date = yesterday },
                        "[NIGHTSHIFT_START]",
                        1,
                        stoppingToken
                    );

                    await punchService.RecalculateAttendanceForNightShiftAsync(yesterday, stoppingToken);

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
                        stoppingToken
                    );

                    AppLogger.Info($"[Scheduler-NightShift] Completed successfully for {yesterday}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[Scheduler-NightShift] ERROR: {ex}");

                    try
                    {
                        using var scope = _services.CreateScope();
                        var audit = scope.ServiceProvider.GetRequiredService<IAuditRepository>();

                        await audit.AddAsync(
                            "AttendanceScheduler",
                            jobId.ToString(),
                            null,
                            new { Error = ex.Message, Date = yesterday },
                            "[NIGHTSHIFT_ERROR]",
                            1,
                            stoppingToken
                        );
                    }
                    catch { /* ignore audit failure */ }
                }
            }
        }
    }
}
