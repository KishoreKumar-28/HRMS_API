using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Utilities.Logging;
using HRMS_Worker.HealthChecks;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for scheduled leave management tasks.
/// Handles monthly accrual credits, yearly entitlement reset, and carry forward processes.
/// Migrated from LeaveBackgroundService to separate Worker Service.
/// Runs daily at configured time in specified timezone (default: midnight IST).
/// </summary>
public sealed class LeaveManagementWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LeaveManagementWorker> _logger;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string? _timeZoneId;

    public LeaveManagementWorker(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger<LeaveManagementWorker> logger)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
        _configuration = configuration;
        _logger = logger;

        var enabled = _configuration.GetValue<bool>("WorkerSchedules:LeaveManagement:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Leave Management Worker is DISABLED in configuration");
        }

        // Parse schedule configuration
        var schedule = _configuration.GetValue<string>("WorkerSchedules:LeaveManagement:Schedule") ?? "00:00";
        var parts = schedule.Split(':');
        var hour = int.Parse(parts[0]);
        var minute = parts.Length > 1 ? int.Parse(parts[1]) : 0;

        _runAtLocalTime = new TimeSpan(hour, minute, 0);
        _timeZoneId = _configuration.GetValue<string>("WorkerSchedules:LeaveManagement:Timezone") ?? "Asia/Kolkata";

        _logger.LogInformation("Leave Management Worker configured: Schedule={Schedule}, Timezone={Timezone}", 
            schedule, _timeZoneId);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue<bool>("WorkerSchedules:LeaveManagement:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Leave Management Worker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation("Leave Management Worker is starting...");
        AppLogger.Info("[LeaveWorker] Started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = NowLocal();
                var next = NextRun(now, _runAtLocalTime);

                _logger.LogInformation("Next leave management run at: {NextRun}", next);
                AppLogger.Info($"[LeaveWorker] Next run at {next:dd-MMM-yyyy HH:mm}");

                var delay = next - now;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, stoppingToken);
                }

                await RunLeaveManagementTasksAsync(stoppingToken);
                
                LeaveWorkerHealthCheck.RecordSuccess();
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Leave worker is stopping gracefully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running Leave Management Worker");
                AppLogger.Error("Error running Leave Background Service scheduler", ex);
                
                LeaveWorkerHealthCheck.RecordFailure();
                
                // Wait before retrying
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Leave Management Worker has stopped");
        AppLogger.Info("[LeaveWorker] Stopped");
    }

    private async Task RunLeaveManagementTasksAsync(CancellationToken stoppingToken)
    {
        var now = NowLocal().Date;
        
        using var scope = _services.CreateScope();
        var leaveBackgroundJobService = scope.ServiceProvider
            .GetRequiredService<ILeaveBackgroundJobService>();

        // Run monthly accrual credits on the 1st of every month
        if (now.Day == 1)
        {
            _logger.LogInformation("Running monthly leave accrual credit for {Month}/{Year}", 
                now.Month, now.Year);
            AppLogger.Info($"Running monthly leave accrual credit for {now.Month}/{now.Year} (all companies)");

            await leaveBackgroundJobService.ProcessMonthlyAccrualCreditsAsync(
                now.Year, 
                (short)now.Month, 
                companyId: null, 
                stoppingToken);

            _logger.LogInformation("Monthly leave accrual credit completed");
        }

        // Run yearly entitlement reset on January 1st
        if (now.Month == 1 && now.Day == 1)
        {
            _logger.LogInformation("Running yearly entitlement reset for {Year}", now.Year);
            AppLogger.Info($"Running yearly entitlement reset for {now.Year} (all companies)");

            await leaveBackgroundJobService.ProcessYearlyEntitlementResetAsync(
                now.Year, 
                companyId: null, 
                stoppingToken);

            _logger.LogInformation("Yearly entitlement reset completed");
        }

        // Run yearly carry forward on December 31st
        if (now.Month == 12 && now.Day == 31)
        {
            _logger.LogInformation("Running yearly leave carry forward for {Year}", now.Year);
            AppLogger.Info($"Running yearly leave carry forward for {now.Year} (all companies)");

            await leaveBackgroundJobService.ProcessYearlyCarryForwardAsync(
                now.Year, 
                companyId: null, 
                stoppingToken);

            _logger.LogInformation("Yearly carry forward completed");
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
