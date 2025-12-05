using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Utilities.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <summary>
    /// Background service that runs scheduled leave management tasks.
    /// Executes monthly accrual credits and yearly carry forward processes.
    /// </summary>
    public class LeaveBackgroundService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceProvider _services;

        public LeaveBackgroundService(IServiceProvider services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            AppLogger.Info("LeaveBackgroundService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.UtcNow.Date;
                    using var scope = _services.CreateScope();
                    var leaveBackgroundJobService = scope.ServiceProvider.GetRequiredService<ILeaveBackgroundJobService>();

                    // Run monthly accrual credits on the 1st of every month (for all companies)
                    if (now.Day == 1)
                    {
                        AppLogger.Info($"Running monthly leave accrual credit for {now.Month}/{now.Year} (all companies)");
                        await leaveBackgroundJobService.ProcessMonthlyAccrualCreditsAsync(now.Year, (short)now.Month, companyId: null, stoppingToken);
                    }

                    // Run yearly entitlement reset on January 1st (for all companies)
                    if (now.Month == 1 && now.Day == 1)
                    {
                        AppLogger.Info($"Running yearly entitlement reset for {now.Year} (all companies)");
                        await leaveBackgroundJobService.ProcessYearlyEntitlementResetAsync(now.Year, companyId: null, stoppingToken);
                    }

                    // Run yearly carry forward on December 31st (for all companies)
                    if (now.Month == 12 && now.Day == 31)
                    {
                        AppLogger.Info($"Running yearly leave carry forward for {now.Year} (all companies)");
                        await leaveBackgroundJobService.ProcessYearlyCarryForwardAsync(now.Year, companyId: null, stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.Error("Error running Leave Background Service scheduler.", ex);
                }

                // Sleep until next midnight
                var nextRun = DateTime.UtcNow.Date.AddDays(1);
                var delay = nextRun - DateTime.UtcNow;
                if (delay < TimeSpan.Zero) delay = TimeSpan.Zero;

                AppLogger.Info($"LeaveBackgroundService: Next scheduled run at {nextRun:yyyy-MM-dd HH:mm:ss} UTC");
                await Task.Delay(delay, stoppingToken);
            }

            AppLogger.Info("LeaveBackgroundService stopped.");
        }
    }
}
