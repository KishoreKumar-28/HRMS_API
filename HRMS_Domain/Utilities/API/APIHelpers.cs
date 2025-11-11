using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.API
{
    public class ApiClientHelper
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiClientHelper> _logger;

        public ApiClientHelper(HttpClient httpClient, ILogger<ApiClientHelper> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ApiResponse<T>> SendRequestAsync<T>(
            string url,
            HttpMethod method,
            object? body = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                using var request = new HttpRequestMessage(method, url);

                // Add headers
                if (headers != null)
                {
                    foreach (var kvp in headers)
                        request.Headers.TryAddWithoutValidation(kvp.Key, kvp.Value);
                }

                // Add request body (if present)
                if (body != null && method != HttpMethod.Get)
                {
                    var json = JsonSerializer.Serialize(body);
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                }

                var response = await _httpClient.SendAsync(request, cancellationToken);
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var data = JsonSerializer.Deserialize<T>(
                        responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return new ApiResponse<T>
                    {
                        IsSuccess = true,
                        StatusCode = (int)response.StatusCode,
                        Message = "Success",
                        Data = data
                    };
                }
                else
                {
                    _logger.LogWarning("API call failed. Status: {Status}, Body: {Body}", response.StatusCode, responseContent);

                    return new ApiResponse<T>
                    {
                        IsSuccess = false,
                        StatusCode = (int)response.StatusCode,
                        Message = "Failure",
                        Error = responseContent
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in API call to {Url}", url);
                return new ApiResponse<T>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = "Error",
                    Error = ex.Message
                };
            }
        }
    }
}
