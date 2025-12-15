using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HRMS_Worker.HealthChecks;

/// <summary>
/// Health check for Log Sync Worker monitoring.
/// Tracks execution success/failure and provides health status.
/// </summary>
public class LogSyncWorkerHealthCheck : IHealthCheck
{
    private static DateTime? _lastSuccessfulRun;
    private static DateTime? _lastFailedRun;
    private static int _consecutiveFailures;
    private static readonly object _lock = new();

    public static void RecordSuccess()
    {
        lock (_lock)
        {
            _lastSuccessfulRun = DateTime.UtcNow;
            _consecutiveFailures = 0;
        }
    }

    public static void RecordFailure()
    {
        lock (_lock)
        {
            _lastFailedRun = DateTime.UtcNow;
            _consecutiveFailures++;
        }
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            // Unhealthy if worker hasn't run successfully in over 15 minutes (runs every 5 minutes)
            if (_lastSuccessfulRun.HasValue)
            {
                var minutesSinceLastSuccess = (DateTime.UtcNow - _lastSuccessfulRun.Value).TotalMinutes;
                if (minutesSinceLastSuccess > 15)
                {
                    return Task.FromResult(HealthCheckResult.Unhealthy(
                        $"Log sync worker hasn't run successfully in {minutesSinceLastSuccess:F1} minutes. Last run: {_lastSuccessfulRun:yyyy-MM-dd HH:mm:ss} UTC"));
                }
            }

            // Degraded if multiple consecutive failures
            if (_consecutiveFailures >= 5)
            {
                return Task.FromResult(HealthCheckResult.Degraded(
                    $"Log sync worker has {_consecutiveFailures} consecutive failures. Last failed: {_lastFailedRun:yyyy-MM-dd HH:mm:ss} UTC"));
            }

            // Healthy
            var message = _lastSuccessfulRun.HasValue
                ? $"Last successful run: {_lastSuccessfulRun:yyyy-MM-dd HH:mm:ss} UTC"
                : "Worker started, waiting for first execution";

            return Task.FromResult(HealthCheckResult.Healthy(message));
        }
    }
}
