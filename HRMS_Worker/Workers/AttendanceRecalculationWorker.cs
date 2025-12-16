using HRMS_Worker.Core.Abstractions;
using HRMS_Worker.Core.Configuration;
using HRMS_Worker.Core.Logging;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for daily attendance recalculation.
/// Calls HRMS API endpoints to trigger recalculation instead of duplicating business logic.
/// </summary>
public sealed class AttendanceRecalculationWorker : BackgroundService
{
    private const string WorkerName = "AttendanceRecalculation";
    
    private readonly IHrmsApiClient _apiClient;
    private readonly WorkerScheduleConfiguration _schedule;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string _timeZoneId;

    public AttendanceRecalculationWorker(
        IHrmsApiClient apiClient,
        IOptions<WorkerSchedulesConfiguration> schedulesConfig)
    {
        _apiClient = apiClient;
        _schedule = schedulesConfig.Value.AttendanceRecalculation;
        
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

                await CallAttendanceRecalculationApiAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                AppLogger.Lifecycle(WorkerName, "STOPPING", "Graceful shutdown requested");
            }
            catch (Exception ex)
            {
                AppLogger.ErrorWithContext(WorkerName, "EXECUTE_LOOP", "Unexpected error in worker loop", ex);
                
                // Wait before retrying to avoid tight loop on persistent errors
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        AppLogger.Lifecycle(WorkerName, "STOPPED", "Worker has exited");
    }

    private async Task CallAttendanceRecalculationApiAsync(CancellationToken ct)
    {
        var localNow = NowLocal();
        var yesterday = DateOnly.FromDateTime(localNow.AddDays(-1));

        AppLogger.ApiCall(WorkerName, "/api/schedulers/run-attendance-recalc", "POST", 
            $"Recalculating attendance for date: {yesterday}");

        try
        {
            // Prepare request payload for API
            var requestPayload = new
            {
                fromDate = yesterday,
                toDate = yesterday,
                companyId = (Guid?)null,
                branchId = (short?)null,
                departmentId = (int?)null,
                divisionId = (int?)null,
                designationId = (int?)null,
                employeeIds = (List<int>?)null
            };

            var jsonContent = JsonSerializer.Serialize(requestPayload);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Call the attendance recalculation API endpoint
            var response = await _apiClient.PostAsync("/api/schedulers/run-attendance-recalc", httpContent, ct);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(ct);
                AppLogger.ApiResult(WorkerName, "/api/schedulers/run-attendance-recalc", 
                    true, (int)response.StatusCode, $"Date: {yesterday}");
                AppLogger.DebugWithContext(WorkerName, "API_RESPONSE", responseBody);
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                AppLogger.ApiResult(WorkerName, "/api/schedulers/run-attendance-recalc", 
                    false, (int)response.StatusCode, errorBody);
            }
        }
        catch (Exception ex)
        {
            AppLogger.ErrorWithContext(WorkerName, "API_CALL", "Fatal error calling attendance recalculation API", ex);
            throw;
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

