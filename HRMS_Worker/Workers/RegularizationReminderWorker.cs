using HRMS_Application.Services.BackgroundService;
using HRMS_Domain.Utilities.Logging;
using HRMS_Worker.HealthChecks;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for sending attendance regularization reminders.
/// Runs daily at configured time to notify employees with pending regularization requests.
/// Migrated from DailyRegularizationReminderService to separate Worker Service.
/// </summary>
public sealed class RegularizationReminderWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RegularizationReminderWorker> _logger;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string? _timeZoneId;

    public RegularizationReminderWorker(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<RegularizationReminderWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;

        var enabled = _configuration.GetValue<bool>("WorkerSchedules:RegularizationReminder:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Regularization Reminder Worker is DISABLED in configuration");
        }

        var schedule = _configuration.GetValue<string>("WorkerSchedules:RegularizationReminder:Schedule") ?? "09:00";
        var parts = schedule.Split(':');
        var hour = int.Parse(parts[0]);
        var minute = parts.Length > 1 ? int.Parse(parts[1]) : 0;

        _runAtLocalTime = new TimeSpan(hour, minute, 0);
        _timeZoneId = _configuration.GetValue<string>("WorkerSchedules:RegularizationReminder:Timezone") ?? "Asia/Kolkata";

        _logger.LogInformation("Regularization reminder worker configured: Schedule={Schedule}, Timezone={Timezone}", 
            schedule, _timeZoneId);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue<bool>("WorkerSchedules:RegularizationReminder:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Regularization Reminder Worker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation("Regularization Reminder Worker is starting...");
        AppLogger.Info("[RegularizationReminderWorker] Started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = NowLocal();
                var next = NextRun(now, _runAtLocalTime);

                _logger.LogInformation("Next regularization reminder at: {NextRun}", next);
                AppLogger.Info($"[RegularizationReminderWorker] Next run at {next:dd-MMM-yyyy HH:mm}");

                var delay = next - now;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, stoppingToken);
                }

                await SendRemindersAsync(stoppingToken);
                
                RegularizationReminderWorkerHealthCheck.RecordSuccess();
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Regularization reminder worker is stopping gracefully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in regularization reminder worker loop");
                AppLogger.Error("[RegularizationReminderWorker] Loop crashed", ex);
                
                RegularizationReminderWorkerHealthCheck.RecordFailure();
                
                // Wait before retrying
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Regularization Reminder Worker has stopped");
        AppLogger.Info("[RegularizationReminderWorker] Stopped");
    }

    private async Task SendRemindersAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        
        // Get the application service that contains all business logic
        var reminderService = scope.ServiceProvider
            .GetRequiredService<DailyRegularizationReminderService>();

        var localNow = NowLocal();
        var yesterday = DateOnly.FromDateTime(localNow.AddDays(-1));

        _logger.LogInformation("Starting regularization reminder process for {Date}", yesterday);
        AppLogger.Info($"[RegularizationReminderWorker] Running daily reminder for {yesterday:dd-MMM-yyyy}");

        try
        {
            // Delegate all business logic to the application service
            await reminderService.RunDailyReminderAsync(ct);

            _logger.LogInformation("Regularization reminder process completed successfully");
            AppLogger.Info("[RegularizationReminderWorker] Reminder process completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during regularization reminder process");
            AppLogger.Error("[RegularizationReminderWorker] Error during reminder process", ex);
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
