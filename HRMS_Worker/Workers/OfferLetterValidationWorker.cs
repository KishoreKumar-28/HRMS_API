using HRMS_Worker.Core.Abstractions;
using HRMS_Worker.Core.Configuration;
using HRMS_Worker.Core.Logging;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace HRMS_Worker.Workers;

/// <summary>
/// Background worker for daily offer letter validation.
/// Automatically identifies and expires offer letters once their validity period lapses.
/// Calls HRMS API endpoint to trigger the expiration process.
/// </summary>
public sealed class OfferLetterValidationWorker : BackgroundService
{
    private const string WorkerName = "OfferLetterValidation";

    private readonly IHrmsApiClient _apiClient;
    private readonly WorkerScheduleConfiguration _schedule;
    private readonly TimeSpan _runAtLocalTime;
    private readonly string _timeZoneId;

    public OfferLetterValidationWorker(
        IHrmsApiClient apiClient,
        IOptions<WorkerSchedulesConfiguration> schedulesConfig)
    {
        _apiClient = apiClient;
        _schedule = schedulesConfig.Value.OfferLetterValidation;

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

                await CallOfferLetterValidationApiAsync(stoppingToken);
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

    private async Task CallOfferLetterValidationApiAsync(CancellationToken ct)
    {
        var localNow = NowLocal();

        AppLogger.ApiCall(WorkerName, "/api/offer-letter-validation/expire-invalid-offers", "POST",
            $"Validating and expiring offer letters as of: {localNow:yyyy-MM-dd HH:mm:ss}");

        try
        {
            // Call the offer letter validation API endpoint
            var response = await _apiClient.PostAsync("/api/offer-letter-validation/expire-invalid-offers", null, ct);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(ct);

                // Try to parse the response to get the count
                try
                {
                    var jsonResponse = JsonSerializer.Deserialize<Dictionary<string, object>>(responseBody);
                    if (jsonResponse != null && jsonResponse.ContainsKey("expiredCount"))
                    {
                        var expiredCount = jsonResponse["expiredCount"].ToString();
                        AppLogger.ApiResult(WorkerName, "/api/offer-letter-validation/expire-invalid-offers",
                            true, (int)response.StatusCode, $"Expired {expiredCount} offer letter(s)");
                    }
                    else
                    {
                        AppLogger.ApiResult(WorkerName, "/api/offer-letter-validation/expire-invalid-offers",
                            true, (int)response.StatusCode, responseBody);
                    }
                }
                catch
                {
                    AppLogger.ApiResult(WorkerName, "/api/offer-letter-validation/expire-invalid-offers",
                        true, (int)response.StatusCode, responseBody);
                }

                AppLogger.DebugWithContext(WorkerName, "API_RESPONSE", responseBody);
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                AppLogger.ApiResult(WorkerName, "/api/offer-letter-validation/expire-invalid-offers",
                    false, (int)response.StatusCode, errorBody);
            }
        }
        catch (Exception ex)
        {
            AppLogger.ErrorWithContext(WorkerName, "API_CALL", "Fatal error calling offer letter validation API", ex);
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
