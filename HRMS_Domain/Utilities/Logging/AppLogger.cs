using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Logging
{
    public static class AppLogger
    {
        private static readonly Logger _logger;

        static AppLogger()
        {
            var config = new LoggingConfiguration();

            // Local file log target
            var logfile = new FileTarget("logfile")
            {
                FileName = Path.Combine(AppContext.BaseDirectory, "logs", "app-${shortdate}.log"),
                Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}|${exception:format=toString}"
            };

            config.AddTarget(logfile);
            config.AddRuleForAllLevels(logfile);

            LogManager.Configuration = config;
            _logger = LogManager.GetCurrentClassLogger();
        }

        public static void Info(string message) => _logger.Info(message);
        public static void Warn(string message) => _logger.Warn(message);
        public static void Error(string message, Exception? ex = null) => _logger.Error(ex, message);
        public static void Debug(string message) => _logger.Debug(message);

        /// <summary>
        /// Uploads all local log files to Azure Blob.
        /// </summary>
        public static async Task UploadLogsToBlobAsync(string connectionString, string containerName)
        {
            try
            {
                string logDir = Path.Combine(AppContext.BaseDirectory, "logs");
                if (!Directory.Exists(logDir)) return;

                var blobServiceClient = new BlobServiceClient(connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                await containerClient.CreateIfNotExistsAsync();

                foreach (var file in Directory.GetFiles(logDir, "*.log"))
                {
                    string blobName = $"logs/{Path.GetFileName(file)}";
                    var blobClient = containerClient.GetBlobClient(blobName);

                    await using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    await blobClient.UploadAsync(fs, overwrite: true);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to upload logs to Blob Storage");
            }
        }
    }
}
