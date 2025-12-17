namespace HRMS_Worker.Core.Abstractions;

/// <summary>
/// Interface for HTTP client operations to HRMS API
/// </summary>
public interface IHrmsApiClient
{
    Task<HttpResponseMessage> PostAsync(string endpoint, HttpContent? content, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> GetAsync(string endpoint, CancellationToken cancellationToken = default);
}
