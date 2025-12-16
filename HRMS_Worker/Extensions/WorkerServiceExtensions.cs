namespace HRMS_Worker.Extensions;

/// <summary>
/// Extension methods for registering HTTP client services required by HRMS Worker.
/// Workers act as schedulers that call API endpoints rather than duplicating business logic.
/// </summary>
public static class WorkerServiceExtensions
{
    /// <summary>
    /// Registers HTTP client for calling HRMS API endpoints from background workers.
    /// This approach keeps workers lightweight and centralizes business logic in the API.
    /// </summary>
    public static IServiceCollection AddWorkerHttpClient(this IServiceCollection services, IConfiguration configuration)
    {
        var apiConfig = configuration.GetSection("HrmsApi");
        var baseUrl = apiConfig["BaseUrl"] ?? throw new InvalidOperationException("HrmsApi:BaseUrl is not configured");
        var serviceAccountToken = apiConfig["ServiceAccountToken"] ?? throw new InvalidOperationException("HrmsApi:ServiceAccountToken is not configured");

        services.AddHttpClient("HrmsApi", client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {serviceAccountToken}");
            client.Timeout = TimeSpan.FromMinutes(10); // Long timeout for background jobs
        });

        return services;
    }
}
