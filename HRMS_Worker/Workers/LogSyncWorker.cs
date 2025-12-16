namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for syncing logs to Azure Blob Storage.
/// Currently disabled - can be implemented later if needed via API endpoint.
/// </summary>
public sealed class LogSyncWorker : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<LogSyncWorker> _logger;

    public LogSyncWorker(
        IConfiguration configuration,
        ILogger<LogSyncWorker> logger)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue<bool>("WorkerSchedules:LogSync:Enabled", false);
        if (!enabled)
        {
            _logger.LogInformation("Log Sync Worker is disabled in configuration. Skipping.");
            return;
        }

        _logger.LogInformation("Log Sync Worker is enabled but not yet implemented for API-based approach.");
        
        // If you need log sync functionality, implement an API endpoint in HRMS_API
        // and call it from here similar to other workers
        
        await Task.CompletedTask;
    }
}

