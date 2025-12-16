using HRMS_Domain.Utilities.Logging;
using HRMS_Worker.HealthChecks;
using HRMS_Worker.Services;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for syncing logs to Azure Blob Storage.
/// Uses worker-specific business logic service.
/// </summary>
public sealed class LogSyncWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LogSyncWorker> _logger;
    private readonly int _intervalMinutes;

    public LogSyncWorker(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<LogSyncWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger;

        var enabled = _configuration.GetValue<bool>("WorkerSchedules:LogSync:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Log Sync Worker is DISABLED in configuration");
        }

        _intervalMinutes = _configuration.GetValue<int>("WorkerSchedules:LogSync:IntervalMinutes", 5);
        _logger.LogInformation("Log Sync Worker configured: Interval={Interval} minutes", _intervalMinutes);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue<bool>("WorkerSchedules:LogSync:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Log Sync Worker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation("Log Sync Worker is starting...");
        AppLogger.Info("[LogSyncWorker] Started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var logSyncService = scope.ServiceProvider.GetRequiredService<LogSyncService>();

                bool azureEnabled = _configuration.GetValue<bool>("AzureBlob:Enabled", false);

                if (!azureEnabled)
                {
                    _logger.LogDebug("Azure Blob Storage is disabled, skipping log sync");
                    LogSyncWorkerHealthCheck.RecordSuccess();
                }
                else
                {
                    _logger.LogDebug("Syncing logs to Azure Blob Storage...");
                    await logSyncService.UploadLogsAsync(stoppingToken);
                    _logger.LogDebug("Log sync completed successfully");
                    LogSyncWorkerHealthCheck.RecordSuccess();
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Log sync worker is stopping gracefully");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Log Sync Worker loop");
                AppLogger.Error("Error in LogSyncService loop", ex);
                LogSyncWorkerHealthCheck.RecordFailure();
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(_intervalMinutes), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        // Perform final log sync on shutdown
        try
        {
            _logger.LogInformation("Performing final log sync before shutdown...");
            
            using var scope = _scopeFactory.CreateScope();
            var logSyncService = scope.ServiceProvider.GetRequiredService<LogSyncService>();
            bool azureEnabled = _configuration.GetValue<bool>("AzureBlob:Enabled", false);

            if (azureEnabled)
            {
                await logSyncService.UploadLogsAsync(CancellationToken.None);
                _logger.LogInformation("Final log sync completed");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during final log sync");
        }

        _logger.LogInformation("Log Sync Worker has stopped");
        AppLogger.Info("[LogSyncWorker] Stopped");
    }
}
