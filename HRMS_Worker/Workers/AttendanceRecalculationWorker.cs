using System.Text;
using System.Text.Json;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for daily attendance recalculation.
/// Calls HRMS API endpoints to trigger recalculation instead of duplicating business logic.
/// </summary>
public sealed class AttendanceRecalculationWorker : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AttendanceRecalculationWorker> _logger;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string? _timeZoneId;

    public AttendanceRecalculationWorker(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<AttendanceRecalculationWorker> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;

        var enabled = _configuration.GetValue<bool>("WorkerSchedules:AttendanceRecalculation:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Attendance Recalculation Worker is DISABLED in configuration");
        }

        var schedule = _configuration.GetValue<string>("WorkerSchedules:AttendanceRecalculation:Schedule") ?? "08:00";
        var parts = schedule.Split(':');
        var hour = int.Parse(parts[0]);
        var minute = parts.Length > 1 ? int.Parse(parts[1]) : 0;

        _runAtLocalTime = new TimeSpan(hour, minute, 0);
        _timeZoneId = _configuration.GetValue<string>("WorkerSchedules:AttendanceRecalculation:Timezone") ?? "Asia/Kolkata";

        _logger.LogInformation("Attendance worker configured: Schedule={Schedule}, Timezone={Timezone}", 
            schedule, _timeZoneId);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue<bool>("WorkerSchedules:AttendanceRecalculation:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Attendance Recalculation Worker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation("Attendance Recalculation Worker is starting...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = NowLocal();
                var next = NextRun(now, _runAtLocalTime);

                _logger.LogInformation("Next attendance recalculation at: {NextRun}", next);

                var delay = next - now;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, stoppingToken);
                }

                await CallAttendanceRecalculationApiAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Attendance worker is stopping gracefully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in attendance worker loop");
                
                // Wait before retrying to avoid tight loop on persistent errors
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Attendance Recalculation Worker has stopped");
    }

    private async Task CallAttendanceRecalculationApiAsync(CancellationToken ct)
    {
        var httpClient = _httpClientFactory.CreateClient("HrmsApi");
        var localNow = NowLocal();
        var yesterday = DateOnly.FromDateTime(localNow.AddDays(-1));

        _logger.LogInformation("Calling API to recalculate attendance for date: {Date}", yesterday);

        try
        {
            // Prepare request payload for API
            var requestPayload = new
            {
                fromDate = yesterday,
                toDate = yesterday,
                // Add any other filters as needed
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
            var response = await httpClient.PostAsync("/api/schedulers/run-attendance-recalc", httpContent, ct);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogInformation("Attendance recalculation API call succeeded for {Date}. Response: {Response}", 
                    yesterday, responseBody);
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Attendance recalculation API call failed. Status: {Status}, Error: {Error}", 
                    response.StatusCode, errorBody);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error calling attendance recalculation API");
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
            _logger.LogWarning(ex, "Failed to convert to timezone {TimeZone}, using local time", _timeZoneId);
            return DateTime.Now;
        }
    }

    private static DateTime NextRun(DateTime now, TimeSpan at)
    {
        var target = now.Date.Add(at);
        return now <= target ? target : target.AddDays(1);
    }
}
