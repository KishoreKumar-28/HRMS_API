using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HRMS_Worker.HealthChecks;

/// <summary>
/// Health check for the Regularization Reminder Worker.
/// Tracks the last successful and failed run times to determine worker health.
/// </summary>
public class RegularizationReminderWorkerHealthCheck : IHealthCheck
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
            // If never run, consider it starting up (healthy)
            if (_lastSuccessfulRun == null && _lastFailedRun == null)
            {
                return Task.FromResult(
                    HealthCheckResult.Healthy("Regularization reminder worker has not run yet (starting up)"));
            }

            // If last successful run was more than 26 hours ago, unhealthy (should run daily)
            if (_lastSuccessfulRun.HasValue)
            {
                var hoursSinceSuccess = (DateTime.UtcNow - _lastSuccessfulRun.Value).TotalHours;
                if (hoursSinceSuccess > 26)
                {
                    return Task.FromResult(
                        HealthCheckResult.Unhealthy(
                            $"Regularization reminder worker has not run successfully in {hoursSinceSuccess:F1} hours. Last success: {_lastSuccessfulRun:yyyy-MM-dd HH:mm:ss} UTC"));
                }
            }

            // If 3+ consecutive failures, degraded
            if (_consecutiveFailures >= 3)
            {
                return Task.FromResult(
                    HealthCheckResult.Degraded(
                        $"Regularization reminder worker has {_consecutiveFailures} consecutive failures. Last failure: {_lastFailedRun:yyyy-MM-dd HH:mm:ss} UTC"));
            }

            // Healthy
            var message = _lastSuccessfulRun.HasValue
                ? $"Last successful run: {_lastSuccessfulRun:yyyy-MM-dd HH:mm:ss} UTC"
                : "Worker is running";

            return Task.FromResult(HealthCheckResult.Healthy(message));
        }
    }
}
