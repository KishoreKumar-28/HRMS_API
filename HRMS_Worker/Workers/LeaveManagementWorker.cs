using HRMS_Worker.Core.Abstractions;
using HRMS_Worker.Core.Configuration;
using HRMS_Worker.Core.Logging;
using Microsoft.Extensions.Options;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for scheduled leave management tasks.
/// Handles monthly accrual credits, yearly entitlement reset, and carry forward processes
/// by calling the HRMS API endpoints.
/// Runs daily at configured time in specified timezone (default: midnight IST).
/// </summary>
public sealed class LeaveManagementWorker : BackgroundService
{
    private const string WorkerName = "LeaveManagement";
    
    private readonly IHrmsApiClient _apiClient;
    private readonly WorkerScheduleConfiguration _schedule;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string _timeZoneId;

    public LeaveManagementWorker(
        IHrmsApiClient apiClient,
        IOptions<WorkerSchedulesConfiguration> schedulesConfig)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _schedule = schedulesConfig.Value.LeaveManagement;
        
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

                await RunLeaveManagementTasksAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                AppLogger.Lifecycle(WorkerName, "STOPPING", "Graceful shutdown requested");
            }
            catch (Exception ex)
            {
                AppLogger.ErrorWithContext(WorkerName, "EXECUTE_LOOP", "Unexpected error in worker loop", ex);
                
                // Wait before retrying
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        AppLogger.Lifecycle(WorkerName, "STOPPED", "Worker has exited");
    }

    private async Task RunLeaveManagementTasksAsync(CancellationToken ct)
    {
        var now = NowLocal().Date;

        // Run monthly accrual credits on the 1st of every month
        if (now.Day == 1)
        {
            AppLogger.ApiCall(WorkerName, "/api/leave/background-jobs/monthly-accrual-credits", "POST", 
                $"Month: {now.Month}, Year: {now.Year}");

            try
            {
                var response = await _apiClient.PostAsync(
                    $"/api/leave/background-jobs/monthly-accrual-credits?year={now.Year}&month={now.Month}", 
                    null, 
                    ct);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync(ct);
                    AppLogger.ApiResult(WorkerName, "/api/leave/background-jobs/monthly-accrual-credits", 
                        true, (int)response.StatusCode, $"Month: {now.Month}/{now.Year}");
                    AppLogger.DebugWithContext(WorkerName, "API_RESPONSE", responseBody);
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync(ct);
                    AppLogger.ApiResult(WorkerName, "/api/leave/background-jobs/monthly-accrual-credits", 
                        false, (int)response.StatusCode, errorBody);
                }
            }
            catch (Exception ex)
            {
                AppLogger.ErrorWithContext(WorkerName, "MONTHLY_ACCRUAL", "Error calling monthly accrual credits API", ex);
            }
        }

        // Run yearly entitlement reset on January 1st
        if (now.Month == 1 && now.Day == 1)
        {
            AppLogger.ApiCall(WorkerName, "/api/leave/background-jobs/yearly-entitlement-reset", "POST", 
                $"Year: {now.Year}");

            try
            {
                var response = await _apiClient.PostAsync(
                    $"/api/leave/background-jobs/yearly-entitlement-reset?year={now.Year}", 
                    null, 
                    ct);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync(ct);
                    AppLogger.ApiResult(WorkerName, "/api/leave/background-jobs/yearly-entitlement-reset", 
                        true, (int)response.StatusCode, $"Year: {now.Year}");
                    AppLogger.DebugWithContext(WorkerName, "API_RESPONSE", responseBody);
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync(ct);
                    AppLogger.ApiResult(WorkerName, "/api/leave/background-jobs/yearly-entitlement-reset", 
                        false, (int)response.StatusCode, errorBody);
                }
            }
            catch (Exception ex)
            {
                AppLogger.ErrorWithContext(WorkerName, "YEARLY_RESET", "Error calling yearly entitlement reset API", ex);
            }
        }

        // Run yearly carry forward on December 31st
        if (now.Month == 12 && now.Day == 31)
        {
            AppLogger.ApiCall(WorkerName, "/api/leave/background-jobs/yearly-carry-forward", "POST", 
                $"Year: {now.Year}");

            try
            {
                var response = await _apiClient.PostAsync(
                    $"/api/leave/background-jobs/yearly-carry-forward?year={now.Year}", 
                    null, 
                    ct);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync(ct);
                    AppLogger.ApiResult(WorkerName, "/api/leave/background-jobs/yearly-carry-forward", 
                        true, (int)response.StatusCode, $"Year: {now.Year}");
                    AppLogger.DebugWithContext(WorkerName, "API_RESPONSE", responseBody);
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync(ct);
                    AppLogger.ApiResult(WorkerName, "/api/leave/background-jobs/yearly-carry-forward", 
                        false, (int)response.StatusCode, errorBody);
                }
            }
            catch (Exception ex)
            {
                AppLogger.ErrorWithContext(WorkerName, "YEARLY_CARRY_FORWARD", "Error calling yearly carry forward API", ex);
            }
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

