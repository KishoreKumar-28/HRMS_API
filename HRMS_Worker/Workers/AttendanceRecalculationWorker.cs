using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Worker.HealthChecks;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for daily attendance recalculation.
/// Migrated from AttendanceUnifiedScheduler to separate Worker Service.
/// </summary>
public sealed class AttendanceRecalculationWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AttendanceRecalculationWorker> _logger;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string? _timeZoneId;

    public AttendanceRecalculationWorker(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<AttendanceRecalculationWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;

        var enabled = _configuration.GetValue<bool>("WorkerSchedules:AttendanceRecalculation:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Attendance Recalculation Worker is DISABLED in configuration");
        }

        var schedule = _configuration.GetValue<string>("WorkerSchedules:AttendanceRecalculation:Schedule") ?? "08:00";
        var parts = schedule.Split(':');
        var hour = int.Parse(parts[0]);
        var minute = parts.Length > 1 ? int.Parse(parts[1]) : 0;

        _runAtLocalTime = new TimeSpan(hour, minute, 0);
        _timeZoneId = _configuration.GetValue<string>("WorkerSchedules:AttendanceRecalculation:Timezone") ?? "Asia/Kolkata";

        _logger.LogInformation("Attendance worker configured: Schedule={Schedule}, Timezone={Timezone}", 
            schedule, _timeZoneId);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue<bool>("WorkerSchedules:AttendanceRecalculation:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Attendance Recalculation Worker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation("Attendance Recalculation Worker is starting...");
        AppLogger.Info("[AttendanceWorker] Started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = NowLocal();
                var next = NextRun(now, _runAtLocalTime);

                _logger.LogInformation("Next attendance recalculation at: {NextRun}", next);
                AppLogger.Info($"[AttendanceWorker] Next run at {next:dd-MMM-yyyy HH:mm}");

                var delay = next - now;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, stoppingToken);
                }

                await RunRecalculationAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Attendance worker is stopping gracefully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in attendance worker loop");
                AppLogger.Error("[AttendanceWorker] Loop crashed", ex);
                
                AttendanceWorkerHealthCheck.RecordFailure();
                
                // Wait before retrying to avoid tight loop on persistent errors
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Attendance Recalculation Worker has stopped");
        AppLogger.Info("[AttendanceWorker] Stopped");
    }

    private async Task RunRecalculationAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var punchService = scope.ServiceProvider.GetRequiredService<IAttendancePunchService>();
        var audit = scope.ServiceProvider.GetRequiredService<IAuditRepository>();

        var localNow = NowLocal();
        var yesterday = DateOnly.FromDateTime(localNow.AddDays(-1));
        var jobId = Guid.NewGuid();
        var startedAt = DateTime.UtcNow;

        _logger.LogInformation("Starting attendance recalculation for date: {Date}", yesterday);
        AppLogger.Info($"[AttendanceWorker] Starting recalculation for {yesterday:dd-MMM-yyyy}");

        try
        {
            // Audit: Job Start
            await audit.AddAsync(
                "AttendanceScheduler",
                jobId.ToString(),
                null,
                new { Date = yesterday, WorkerType = "Dedicated" },
                "[ATTENDANCE_SCHEDULER_START]",
                1,
                ct
            );

            // 1. DAY SHIFT RECALCULATION
            try
            {
                _logger.LogInformation("Running DAY SHIFT recalculation...");
                AppLogger.Info("[AttendanceWorker] Running DAY SHIFT recalculation...");
                
                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday }, "[DAYSHIFT_START]", 1, ct);

                await punchService.RecalculateAttendanceForDayShiftAsync(yesterday, ct);

                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday }, "[DAYSHIFT_COMPLETE]", 1, ct);

                _logger.LogInformation("DAY SHIFT recalculation completed");
                AppLogger.Info("[AttendanceWorker] DAY SHIFT completed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during DAY SHIFT recalculation");
                AppLogger.Error("[AttendanceWorker] DAY SHIFT ERROR", ex);
                
                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday, Error = ex.Message }, "[DAYSHIFT_ERROR]", 1, ct);
            }

            // 2. NIGHT SHIFT RECALCULATION
            try
            {
                _logger.LogInformation("Running NIGHT SHIFT recalculation...");
                AppLogger.Info("[AttendanceWorker] Running NIGHT SHIFT recalculation...");
                
                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday }, "[NIGHTSHIFT_START]", 1, ct);

                await punchService.RecalculateAttendanceForNightShiftAsync(yesterday, ct);

                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday }, "[NIGHTSHIFT_COMPLETE]", 1, ct);

                _logger.LogInformation("NIGHT SHIFT recalculation completed");
                AppLogger.Info("[AttendanceWorker] NIGHT SHIFT completed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during NIGHT SHIFT recalculation");
                AppLogger.Error("[AttendanceWorker] NIGHT SHIFT ERROR", ex);
                
                await audit.AddAsync("AttendanceScheduler", jobId.ToString(), null,
                    new { Date = yesterday, Error = ex.Message }, "[NIGHTSHIFT_ERROR]", 1, ct);
            }

            // Audit: Job Complete
            var duration = (DateTime.UtcNow - startedAt).TotalSeconds;
            await audit.AddAsync(
                "AttendanceScheduler",
                jobId.ToString(),
                null,
                new
                {
                    CompletedAt = DateTime.UtcNow,
                    DurationSeconds = duration,
                    Date = yesterday,
                    WorkerType = "Dedicated"
                },
                "[ATTENDANCE_SCHEDULER_COMPLETE]",
                1,
                ct
            );

            _logger.LogInformation("Attendance recalculation completed for {Date} in {Duration:F2}s", 
                yesterday, duration);
            AppLogger.Info($"[AttendanceWorker] FINISHED for {yesterday:dd-MMM-yyyy} in {duration:F2}s");

            AttendanceWorkerHealthCheck.RecordSuccess();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error during attendance recalculation");
            AppLogger.Error("[AttendanceWorker] FATAL ERROR", ex);
            
            AttendanceWorkerHealthCheck.RecordFailure();
            
            await audit.AddAsync(
                "AttendanceScheduler",
                jobId.ToString(),
                null,
                new { Date = yesterday, Error = ex.Message, WorkerType = "Dedicated" },
                "[ATTENDANCE_SCHEDULER_ERROR]",
                1,
                ct
            );

            throw;
        }
    }

    private DateTime NowLocal()
    {
        if (string.IsNullOrWhiteSpace(_timeZoneId))
            return DateTime.Now;

        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(_timeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to convert to timezone {TimeZone}, using local time", _timeZoneId);
            return DateTime.Now;
        }
    }

    private static DateTime NextRun(DateTime now, TimeSpan at)
    {
        var target = now.Date.Add(at);
        return now <= target ? target : target.AddDays(1);
    }
}
