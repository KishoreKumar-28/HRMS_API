using HRMS_Domain.Utilities.Logging;

namespace HRMS_Worker.Services;

/// <summary>
/// Business logic for synchronizing logs to Azure Blob Storage.
/// This service is specific to the worker context.
/// </summary>
public sealed class LogSyncService
{
    private readonly IConfiguration _config;

    public LogSyncService(IConfiguration config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
    }

    /// <summary>
    /// Uploads logs to Azure Blob Storage.
    /// </summary>
    public async Task UploadLogsAsync(CancellationToken ct)
    {
        try
        {
            string? conn = _config["AzureBlob:ConnectionString"];
            string? container = _config["AzureBlob:LogContainerName"];

            if (string.IsNullOrEmpty(conn) || string.IsNullOrEmpty(container))
            {
                AppLogger.Error("[LogSync] Azure Blob configuration is missing or invalid.");
                return;
            }

            AppLogger.Info("[LogSync] Starting log upload to Azure Blob Storage...");
            await AppLogger.UploadLogsToBlobAsync(conn, container);
            AppLogger.Info("[LogSync] Log upload completed successfully.");
        }
        catch (Exception ex)
        {
            AppLogger.Error("[LogSync] Error uploading logs to Azure Blob Storage", ex);
        }
    }
}
