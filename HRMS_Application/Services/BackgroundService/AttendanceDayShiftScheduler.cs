using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS_Application.Services.BackgroundService
{
    public class AttendanceDayShiftScheduler : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceProvider _services;

        public AttendanceDayShiftScheduler(IServiceProvider services)
        {
            _services = services;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;

                // Next run at 12:00 AM
                var nextRun = now.Date.AddDays(1).AddHours(0).AddMinutes(0);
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

                    AppLogger.Info($"[Scheduler-DayShift] Running for {yesterday}");

                    // ---------- AUDIT START ----------
                    await audit.AddAsync(
                        "AttendanceScheduler",
                        jobId.ToString(),
                        null,
                        new { Scheduler = "DayShift", Date = yesterday },
                        "[DAYSHIFT_START]",
                        1,
                        stoppingToken
                    );

                    // Execute recalculation
                    await punchService.RecalculateAttendanceForDayShiftAsync(yesterday, stoppingToken);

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
                        "[DAYSHIFT_COMPLETE]",
                        1,
                        stoppingToken
                    );

                    AppLogger.Info($"[Scheduler-DayShift] Completed successfully for {yesterday}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[Scheduler-DayShift] ERROR: {ex}");

                    try
                    {
                        using var scope = _services.CreateScope();
                        var audit = scope.ServiceProvider.GetRequiredService<IAuditRepository>();

                        await audit.AddAsync(
                            "AttendanceScheduler",
                            jobId.ToString(),
                            null,
                            new { Error = ex.Message, Date = yesterday },
                            "[DAYSHIFT_ERROR]",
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
