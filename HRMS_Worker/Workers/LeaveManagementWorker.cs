namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for scheduled leave management tasks.
/// Handles monthly accrual credits, yearly entitlement reset, and carry forward processes
/// by calling the HRMS API endpoints.
/// Runs daily at configured time in specified timezone (default: midnight IST).
/// </summary>
public sealed class LeaveManagementWorker : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LeaveManagementWorker> _logger;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string? _timeZoneId;

    public LeaveManagementWorker(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<LeaveManagementWorker> logger)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _configuration = configuration;
        _logger = logger;

        var enabled = _configuration.GetValue<bool>("WorkerSchedules:LeaveManagement:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Leave Management Worker is DISABLED in configuration");
        }

        // Parse schedule configuration
        var schedule = _configuration.GetValue<string>("WorkerSchedules:LeaveManagement:Schedule") ?? "00:00";
        var parts = schedule.Split(':');
        var hour = int.Parse(parts[0]);
        var minute = parts.Length > 1 ? int.Parse(parts[1]) : 0;

        _runAtLocalTime = new TimeSpan(hour, minute, 0);
        _timeZoneId = _configuration.GetValue<string>("WorkerSchedules:LeaveManagement:Timezone") ?? "Asia/Kolkata";

        _logger.LogInformation("Leave Management Worker configured: Schedule={Schedule}, Timezone={Timezone}", 
            schedule, _timeZoneId);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue<bool>("WorkerSchedules:LeaveManagement:Enabled", true);
        if (!enabled)
        {
            _logger.LogWarning("Leave Management Worker is disabled. Exiting.");
            return;
        }

        _logger.LogInformation("Leave Management Worker is starting...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = NowLocal();
                var next = NextRun(now, _runAtLocalTime);

                _logger.LogInformation("Next leave management run at: {NextRun}", next);

                var delay = next - now;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, stoppingToken);
                }

                await RunLeaveManagementTasksAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Leave worker is stopping gracefully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running Leave Management Worker");
                
                // Wait before retrying
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Leave Management Worker has stopped");
    }

    private async Task RunLeaveManagementTasksAsync(CancellationToken ct)
    {
        var now = NowLocal().Date;
        var httpClient = _httpClientFactory.CreateClient("HrmsApi");

        // Run monthly accrual credits on the 1st of every month
        if (now.Day == 1)
        {
            _logger.LogInformation("Calling API for monthly leave accrual credit: {Month}/{Year}", 
                now.Month, now.Year);

            try
            {
                var response = await httpClient.PostAsync(
                    $"/api/leave/background-jobs/monthly-accrual-credits?year={now.Year}&month={now.Month}", 
                    null, 
                    ct);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogInformation("Monthly accrual credits completed. Response: {Response}", responseBody);
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogError("Monthly accrual credits failed. Status: {Status}, Error: {Error}", 
                        response.StatusCode, errorBody);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling monthly accrual credits API");
            }
        }

        // Run yearly entitlement reset on January 1st
        if (now.Month == 1 && now.Day == 1)
        {
            _logger.LogInformation("Calling API for yearly entitlement reset: {Year}", now.Year);

            try
            {
                var response = await httpClient.PostAsync(
                    $"/api/leave/background-jobs/yearly-entitlement-reset?year={now.Year}", 
                    null, 
                    ct);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogInformation("Yearly entitlement reset completed. Response: {Response}", responseBody);
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogError("Yearly entitlement reset failed. Status: {Status}, Error: {Error}", 
                        response.StatusCode, errorBody);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling yearly entitlement reset API");
            }
        }

        // Run yearly carry forward on December 31st
        if (now.Month == 12 && now.Day == 31)
        {
            _logger.LogInformation("Calling API for yearly leave carry forward: {Year}", now.Year);

            try
            {
                var response = await httpClient.PostAsync(
                    $"/api/leave/background-jobs/yearly-carry-forward?year={now.Year}", 
                    null, 
                    ct);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogInformation("Yearly carry forward completed. Response: {Response}", responseBody);
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogError("Yearly carry forward failed. Status: {Status}, Error: {Error}", 
                        response.StatusCode, errorBody);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling yearly carry forward API");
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
