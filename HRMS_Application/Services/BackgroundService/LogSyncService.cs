using HRMS_Domain.Utilities.Logging;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.BackgroundService
{
    public class LogSyncService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IConfiguration _config;

        public LogSyncService(IConfiguration config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    string? conn = _config["AzureBlob:ConnectionString"];
                    string? container = _config["AzureBlob:LogContainerName"];

                    if (string.IsNullOrEmpty(conn) || string.IsNullOrEmpty(container))
                    {
                        AppLogger.Error("Azure Blob configuration is missing or invalid.");
                        continue;
                    }

                    await AppLogger.UploadLogsToBlobAsync(conn, container);
                }
                catch (Exception ex)
                {
                    AppLogger.Error("Error in LogSyncService loop", ex);
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}
