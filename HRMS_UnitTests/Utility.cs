using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_UnitTests
{
    public class Utility
    {
         
        private async Task LogResult(string LogDirectory, string LogFile,
    string testName,
    bool passed,
    object inputData,
    string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory); // Ensure folder exists

            var status = passed ? "PASS" : "FAIL";

            var logEntry = new System.Text.StringBuilder();
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine($"Test Method : {testName}");
            logEntry.AppendLine($"Status      : {status}");
            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

            if (!passed && !string.IsNullOrEmpty(errorMessage))
            {
                logEntry.AppendLine($"Error       : {errorMessage}");
            }

            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine();

            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
        }
    }

}
