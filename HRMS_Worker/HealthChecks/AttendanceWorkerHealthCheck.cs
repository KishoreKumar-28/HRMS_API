using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HRMS_Worker.HealthChecks;

/// <summary>
/// Health check for Attendance Recalculation Worker monitoring.
/// Tracks execution success/failure and provides health status.
/// </summary>
public class AttendanceWorkerHealthCheck : IHealthCheck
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
            // Unhealthy if worker hasn't run successfully in over 26 hours (should run daily)
            if (_lastSuccessfulRun.HasValue)
            {
                var hoursSinceLastSuccess = (DateTime.UtcNow - _lastSuccessfulRun.Value).TotalHours;
                if (hoursSinceLastSuccess > 26)
                {
                    return Task.FromResult(HealthCheckResult.Unhealthy(
                        $"Attendance worker hasn't run successfully in {hoursSinceLastSuccess:F1} hours. Last run: {_lastSuccessfulRun:yyyy-MM-dd HH:mm:ss} UTC"));
                }
            }

            // Degraded if multiple consecutive failures
            if (_consecutiveFailures >= 3)
            {
                return Task.FromResult(HealthCheckResult.Degraded(
                    $"Attendance worker has {_consecutiveFailures} consecutive failures. Last failed: {_lastFailedRun:yyyy-MM-dd HH:mm:ss} UTC"));
            }

            // Healthy
            var message = _lastSuccessfulRun.HasValue
                ? $"Last successful run: {_lastSuccessfulRun:yyyy-MM-dd HH:mm:ss} UTC"
                : "Worker started, waiting for first execution";

            return Task.FromResult(HealthCheckResult.Healthy(message));
        }
    }
}
