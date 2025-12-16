using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;

namespace HRMS_Worker.Services;

/// <summary>
/// Business logic for unified attendance recalculation.
/// Handles both day-shift and night-shift attendance recalculations.
/// This service is specific to the worker context.
/// </summary>
public sealed class AttendanceUnifiedSchedulerService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public AttendanceUnifiedSchedulerService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    /// <summary>
    /// Executes attendance recalculation for a specific date.
    /// Includes both day-shift and night-shift calculations.
    /// </summary>
    public async Task RunRecalculationAsync(DateOnly date, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var punchService = scope.ServiceProvider.GetRequiredService<IAttendancePunchService>();
        var audit = scope.ServiceProvider.GetRequiredService<IAuditRepository>();

        var jobId = Guid.NewGuid();
        var startedAt = DateTime.UtcNow;

        AppLogger.Info($"[AttendanceScheduler] Started for {date:dd-MMM-yyyy}");

        await audit.AddAsync(
            "AttendanceScheduler",
            jobId.ToString(),
            null,
            new { Date = date },
            "[ATTENDANCE_SCHEDULER_START]",
            1,
            ct
        );

        // 1. DAY SHIFT RECALCULATION
        try
        {
            AppLogger.Info("[AttendanceScheduler] Running DAY SHIFT recalculation...");
            await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                new { Date = date }, "[DAYSHIFT_START]", 1, ct);

            await punchService.RecalculateAttendanceForDayShiftAsync(date, ct);

            await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                new { Date = date }, "[DAYSHIFT_COMPLETE]", 1, ct);

            AppLogger.Info("[AttendanceScheduler] DAY SHIFT completed.");
        }
        catch (Exception ex)
        {
            AppLogger.Error("[AttendanceScheduler] DAY SHIFT ERROR", ex);
            await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                new { Date = date, Error = ex.Message }, "[DAYSHIFT_ERROR]", 1, ct);
        }

        // 2. NIGHT SHIFT RECALCULATION
        try
        {
            AppLogger.Info("[AttendanceScheduler] Running NIGHT SHIFT recalculation...");
            await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                new { Date = date }, "[NIGHTSHIFT_START]", 1, ct);

            await punchService.RecalculateAttendanceForNightShiftAsync(date, ct);

            await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                new { Date = date }, "[NIGHTSHIFT_COMPLETE]", 1, ct);

            AppLogger.Info("[AttendanceScheduler] NIGHT SHIFT completed.");
        }
        catch (Exception ex)
        {
            AppLogger.Error("[AttendanceScheduler] NIGHT SHIFT ERROR", ex);
            await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                new { Date = date, Error = ex.Message }, "[NIGHTSHIFT_ERROR]", 1, ct);
        }

        await audit.AddAsync(
            "AttendanceScheduler",
            jobId.ToString(),
            null,
            new
            {
                CompletedAt = DateTime.UtcNow,
                DurationSeconds = (DateTime.UtcNow - startedAt).TotalSeconds,
                Date = date
            },
            "[ATTENDANCE_SCHEDULER_COMPLETE]",
            1,
            ct
        );

        AppLogger.Info($"[AttendanceScheduler] FINISHED for {date:dd-MMM-yyyy}");
    }
}
