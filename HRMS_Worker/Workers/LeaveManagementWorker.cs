using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Utilities.Logging;
using HRMS_Worker.HealthChecks;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for scheduled leave management tasks.
/// Handles monthly accrual credits, yearly entitlement reset, and carry forward processes.
/// Migrated from LeaveBackgroundService to separate Worker Service.
/// </summary>
public sealed class LeaveManagementWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LeaveManagementWorker> _logger;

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
                var now = DateTime.UtcNow.Date;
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
            }

            // Sleep until next midnight UTC
            var nextRun = DateTime.UtcNow.Date.AddDays(1);
            var delay = nextRun - DateTime.UtcNow;
            if (delay < TimeSpan.Zero) 
                delay = TimeSpan.Zero;

            _logger.LogInformation("Leave worker: Next scheduled run at {NextRun} UTC", nextRun);
            AppLogger.Info($"LeaveBackgroundService: Next scheduled run at {nextRun:yyyy-MM-dd HH:mm:ss} UTC");
            
            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Leave Management Worker has stopped");
        AppLogger.Info("[LeaveWorker] Stopped");
    }
}
