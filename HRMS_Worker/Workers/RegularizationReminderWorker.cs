using System.Text;
using System.Text.Json;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for sending attendance regularization reminders.
/// Runs daily at configured time and calls the HRMS API to trigger reminder notifications.
/// </summary>
public sealed class RegularizationReminderWorker : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RegularizationReminderWorker> _logger;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string? _timeZoneId;

    public RegularizationReminderWorker(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<RegularizationReminderWorker> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;

        var enabled = _configuration.GetValue<bool>("WorkerSchedules:RegularizationReminder:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Regularization Reminder Worker is DISABLED in configuration");
        }

        var schedule = _configuration.GetValue<string>("WorkerSchedules:RegularizationReminder:Schedule") ?? "09:00";
        var parts = schedule.Split(':');
        var hour = int.Parse(parts[0]);
        var minute = parts.Length > 1 ? int.Parse(parts[1]) : 0;

        _runAtLocalTime = new TimeSpan(hour, minute, 0);
        _timeZoneId = _configuration.GetValue<string>("WorkerSchedules:RegularizationReminder:Timezone") ?? "Asia/Kolkata";

        _logger.LogInformation("Regularization reminder worker configured: Schedule={Schedule}, Timezone={Timezone}", 
            schedule, _timeZoneId);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue<bool>("WorkerSchedules:RegularizationReminder:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Regularization Reminder Worker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation("Regularization Reminder Worker is starting...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = NowLocal();
                var next = NextRun(now, _runAtLocalTime);

                _logger.LogInformation("Next regularization reminder at: {NextRun}", next);

                var delay = next - now;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, stoppingToken);
                }

                await CallRegularizationReminderApiAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Regularization reminder worker is stopping gracefully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in regularization reminder worker loop");
                
                // Wait before retrying
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Regularization Reminder Worker has stopped");
    }

    private async Task CallRegularizationReminderApiAsync(CancellationToken ct)
    {
        var httpClient = _httpClientFactory.CreateClient("HrmsApi");
        var localNow = NowLocal();
        var yesterday = DateOnly.FromDateTime(localNow.AddDays(-1));

        _logger.LogInformation("Calling API to send regularization reminders for date: {Date}", yesterday);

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

            // Call the regularization reminder API endpoint
            var response = await httpClient.PostAsync("/api/schedulers/run-regularization-reminder", httpContent, ct);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogInformation("Regularization reminder API call succeeded for {Date}. Response: {Response}", 
                    yesterday, responseBody);
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Regularization reminder API call failed. Status: {Status}, Error: {Error}", 
                    response.StatusCode, errorBody);
                throw new HttpRequestException($"API call failed with status {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error calling regularization reminder API");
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
