using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Utilities.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveSchedulerBackgroundService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceProvider _services;
        public LeaveSchedulerBackgroundService(IServiceProvider services)
        {
            _services = services;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            AppLogger.Info("LeaveSchedulerBackgroundService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.UtcNow.Date;
                    using var scope = _services.CreateScope();
                    var leaveService = scope.ServiceProvider.GetRequiredService<ILeaveManagerService>();

                    if (now.Day == 1)
                    {
                        AppLogger.Info($"Running monthly leave credit for {now.Month}/{now.Year}");

                        await leaveService.ProcessMonthlyCreditsAsync(now.Year, now.Month, stoppingToken);
                        await leaveService.ProcessMonthlyCarryForwardAsync(now.Year, now.Month, stoppingToken);
                    }

                    if (now.Month == 12 && now.Day == 31)
                    {
                        AppLogger.Info($"Running yearly leave carry forward for {now.Year}");
                            
                        await leaveService.ProcessYearlyCarryForwardAsync(now.Year, stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.Error("Error running Leave Scheduler.", ex);
                }

                // Sleeps until next midnight
                var nextRun = DateTime.UtcNow.Date.AddDays(1);
                var delay = nextRun - DateTime.UtcNow;
                if (delay < TimeSpan.Zero) delay = TimeSpan.Zero;

                await Task.Delay(delay, stoppingToken);
            }
        }
    }
}
