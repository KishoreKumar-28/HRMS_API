using HRMS_Worker.Core.Abstractions;
using HRMS_Worker.Core.Configuration;
using HRMS_Worker.Core.Logging;
using HRMS_Worker.Infrastructure.Http;

namespace HRMS_Worker.Extensions;

/// <summary>
/// Extension methods for registering HTTP client services required by HRMS Worker.
/// Workers act as schedulers that call API endpoints rather than duplicating business logic.
/// Follows clean architecture principles with proper abstractions and configuration.
/// </summary>
public static class WorkerServiceExtensions
{
    /// <summary>
    /// Registers HTTP client for calling HRMS API endpoints from background workers.
    /// This approach keeps workers lightweight and centralizes business logic in the API.
    /// </summary>
    public static IServiceCollection AddWorkerHttpClient(this IServiceCollection services, IConfiguration configuration)
    {
        // Bind and register configuration
        var apiConfig = configuration.GetSection(HrmsApiConfiguration.SectionName).Get<HrmsApiConfiguration>()
            ?? throw new InvalidOperationException($"{HrmsApiConfiguration.SectionName} configuration is missing");

        if (string.IsNullOrWhiteSpace(apiConfig.BaseUrl))
            throw new InvalidOperationException($"{HrmsApiConfiguration.SectionName}:BaseUrl is not configured");

        if (string.IsNullOrWhiteSpace(apiConfig.ServiceAccountToken))
            throw new InvalidOperationException($"{HrmsApiConfiguration.SectionName}:ServiceAccountToken is not configured");

        services.Configure<HrmsApiConfiguration>(configuration.GetSection(HrmsApiConfiguration.SectionName));
        services.Configure<WorkerSchedulesConfiguration>(configuration.GetSection(WorkerSchedulesConfiguration.SectionName));

        // Register HTTP client with configuration
        services.AddHttpClient("HrmsApi", client =>
        {
            client.BaseAddress = new Uri(apiConfig.BaseUrl);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiConfig.ServiceAccountToken}");
            client.Timeout = TimeSpan.FromSeconds(apiConfig.TimeoutSeconds);
        });

        // Register API client abstraction
        services.AddSingleton<IHrmsApiClient, HrmsApiClient>();

        AppLogger.Info($"HRMS API Client configured: BaseUrl={apiConfig.BaseUrl}, Timeout={apiConfig.TimeoutSeconds}s");

        return services;
    }
}

