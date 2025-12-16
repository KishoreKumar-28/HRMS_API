using HRMS_Worker.Core.Abstractions;
using HRMS_Worker.Core.Logging;

namespace HRMS_Worker.Infrastructure.Http;

/// <summary>
/// Implementation of HRMS API client using HttpClientFactory
/// </summary>
public sealed class HrmsApiClient : IHrmsApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _clientName = "HrmsApi";

    public HrmsApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<HttpResponseMessage> PostAsync(string endpoint, HttpContent? content, CancellationToken cancellationToken = default)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient(_clientName);
            AppLogger.Debug($"POST request to {endpoint}");
            return await httpClient.PostAsync(endpoint, content, cancellationToken);
        }
        catch (Exception ex)
        {
            AppLogger.Error($"HTTP POST failed for {endpoint}", ex);
            throw;
        }
    }

    public async Task<HttpResponseMessage> GetAsync(string endpoint, CancellationToken cancellationToken = default)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient(_clientName);
            AppLogger.Debug($"GET request to {endpoint}");
            return await httpClient.GetAsync(endpoint, cancellationToken);
        }
        catch (Exception ex)
        {
            AppLogger.Error($"HTTP GET failed for {endpoint}", ex);
            throw;
        }
    }
}
