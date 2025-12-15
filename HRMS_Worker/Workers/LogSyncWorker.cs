using HRMS_Domain.Utilities.Logging;
using HRMS_Worker.HealthChecks;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for syncing logs to Azure Blob Storage.
/// Migrated from LogSyncService to separate Worker Service.
/// </summary>
public sealed class LogSyncWorker : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<LogSyncWorker> _logger;
    private readonly int _intervalMinutes;

    public LogSyncWorker(
        IConfiguration configuration,
        ILogger<LogSyncWorker> logger)
    {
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
                string? connectionString = _configuration["AzureBlobStorage:ConnectionString"];
                string? containerName = _configuration["AzureBlobStorage:ContainerName"];
                bool azureEnabled = _configuration.GetValue<bool>("AzureBlobStorage:Enabled", false);

                if (!azureEnabled)
                {
                    _logger.LogDebug("Azure Blob Storage is disabled, skipping log sync");
                    LogSyncWorkerHealthCheck.RecordSuccess();
                }
                else if (string.IsNullOrEmpty(connectionString) || string.IsNullOrEmpty(containerName))
                {
                    _logger.LogWarning("Azure Blob configuration is missing or invalid");
                    AppLogger.Error("Azure Blob configuration is missing or invalid.");
                    LogSyncWorkerHealthCheck.RecordFailure();
                }
                else
                {
                    _logger.LogDebug("Syncing logs to Azure Blob Storage...");
                    await AppLogger.UploadLogsToBlobAsync(connectionString, containerName);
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
            
            string? connectionString = _configuration["AzureBlobStorage:ConnectionString"];
            string? containerName = _configuration["AzureBlobStorage:ContainerName"];
            bool azureEnabled = _configuration.GetValue<bool>("AzureBlobStorage:Enabled", false);

            if (azureEnabled && !string.IsNullOrEmpty(connectionString) && !string.IsNullOrEmpty(containerName))
            {
                await AppLogger.UploadLogsToBlobAsync(connectionString, containerName);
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
