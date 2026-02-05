using HRMS_Worker.Core.Abstractions;
using HRMS_Worker.Core.Configuration;
using HRMS_Worker.Core.Logging;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for daily probation expiration checks.
/// Automatically identifies employees whose probation has ended.
/// Calls HRMS API endpoint to trigger the workflow.
/// </summary>
public sealed class ProbationWorker : BackgroundService
{
    private const string WorkerName = "ProbationWorker";

    private readonly IHrmsApiClient _apiClient;
    private readonly WorkerScheduleConfiguration _schedule;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string _timeZoneId;

    public ProbationWorker(
        IHrmsApiClient apiClient,
        IOptions<WorkerSchedulesConfiguration> schedulesConfig)
    {
        _apiClient = apiClient;
        _schedule = schedulesConfig.Value.Probation;

        if (!_schedule.Enabled)
        {
            AppLogger.WarnWithContext(WorkerName, "INITIALIZATION", "Worker is DISABLED in configuration");
        }

        _runAtLocalTime = _schedule.GetScheduleTimeSpan();
        _timeZoneId = _schedule.Timezone;

        AppLogger.InfoWithContext(WorkerName, "INITIALIZATION",
            $"Configured - Schedule: {_schedule.Schedule}, Timezone: {_timeZoneId}, Enabled: {_schedule.Enabled}");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_schedule.Enabled)
        {
            AppLogger.WarnWithContext(WorkerName, "EXECUTE", "Worker is disabled. Exiting.");
            return;
        }

        AppLogger.Lifecycle(WorkerName, "STARTING", "Beginning execution loop");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = NowLocal();
                var next = NextRun(now, _runAtLocalTime);

                AppLogger.Schedule(WorkerName, next, _timeZoneId);

                var delay = next - now;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, stoppingToken);
                }

                await CallProbationApiAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                AppLogger.Lifecycle(WorkerName, "STOPPING", "Graceful shutdown requested");
            }
            catch (Exception ex)
            {
                AppLogger.ErrorWithContext(WorkerName, "EXECUTE_LOOP", "Unexpected error in worker loop", ex);
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        AppLogger.Lifecycle(WorkerName, "STOPPED", "Worker has exited");
    }

    private async Task CallProbationApiAsync(CancellationToken ct)
    {
        var localNow = NowLocal();

        AppLogger.ApiCall(WorkerName, "/api/employee-probation/process-expirations", "POST",
            $"Checking probation expirations as of: {localNow:yyyy-MM-dd HH:mm:ss}");

        try
        {
            var response = await _apiClient.PostAsync("/api/employee-probation/process-expirations", null, ct);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(ct);
                AppLogger.ApiResult(WorkerName, "/api/employee-probation/process-expirations",
                    true, (int)response.StatusCode, responseBody);
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                AppLogger.ApiResult(WorkerName, "/api/employee-probation/process-expirations",
                    false, (int)response.StatusCode, errorBody);
            }
        }
        catch (Exception ex)
        {
            AppLogger.ErrorWithContext(WorkerName, "API_CALL", "Fatal error calling probation API", ex);
        }
    }

    private DateTime NowLocal()
    {
        if (string.IsNullOrWhiteSpace(_timeZoneId))
            return DateTime.Now;

        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(_timeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
        }
        catch (Exception ex)
        {
            AppLogger.WarnWithContext(WorkerName, "TIMEZONE",
                $"Failed to convert to timezone {_timeZoneId}, using local time", ex);
            return DateTime.Now;
        }
    }

    private static DateTime NextRun(DateTime now, TimeSpan at)
    {
        var target = now.Date.Add(at);
        return now <= target ? target : target.AddDays(1);
    }
}
