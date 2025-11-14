using HRMS_Application.Interfaces.IIntervals;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Intervals;
using HRMS_Infrastructure.Interfaces.IIntervalsRepo;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace HRMS_Application.Services.Intervals
{
    public class IntervalsService : IIntervalsService
    {
        private readonly HttpClient _httpClient;
        private readonly IIntervalsRepository _repository;
        private readonly string _baseUrl;

        public IntervalsService(
            HttpClient httpClient,
            IIntervalsRepository repository,
            IOptions<IntervalsApiSettings> settings)
        {
            _httpClient = httpClient;
            _repository = repository;
            _baseUrl = settings.Value.BaseUrl?.TrimEnd('/') + "/";
        }

        /// <summary>
        /// Sets the authorization header for Intervals API requests
        /// </summary>
        private async Task SetAuthHeaderAsync(Guid companyId, short branchId)
        {
            var plainToken = await _repository.GetDecodedTokenAsync(companyId, branchId);

            if (string.IsNullOrEmpty(plainToken))
                throw new Exception("Invalid or missing Intervals token.");

            // Username is constant per Intervals documentation
            //string username = "8jfpmd6xomd";
            string credentials = $"{plainToken}:{plainToken}";
            string encodedAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", encodedAuth);

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        /// <summary>
        /// Fetches dashboard metrics from Intervals API
        /// </summary>
        public async Task<IntervalsDashboardDto> GetDashboardSummaryAsync(Guid companyId, short branchId)
        {
            await SetAuthHeaderAsync(companyId, branchId);

            // API requests
            var activeProjectsResp = await _httpClient.GetAsync($"{_baseUrl}project?active=true");
            var billableProjectsResp = await _httpClient.GetAsync($"{_baseUrl}project?active=true&billable=true");
            var nonBillableProjectsResp = await _httpClient.GetAsync($"{_baseUrl}project?active=true&billable=false");
            var activeClientsResp = await _httpClient.GetAsync($"{_baseUrl}client?active=true");
            var timeEntriesResp = await _httpClient.GetAsync($"{_baseUrl}time/");

            // Read JSON
            var activeProjJson = await activeProjectsResp.Content.ReadAsStringAsync();
            var billableProjJson = await billableProjectsResp.Content.ReadAsStringAsync();
            var nonBillableProjJson = await nonBillableProjectsResp.Content.ReadAsStringAsync();
            var clientsJson = await activeClientsResp.Content.ReadAsStringAsync();
            var timeJson = await timeEntriesResp.Content.ReadAsStringAsync();

            // Intervals sometimes returns HTML error page -> detect & fail fast
            if (activeProjJson.TrimStart().StartsWith("<") ||
                clientsJson.TrimStart().StartsWith("<") ||
                timeJson.TrimStart().StartsWith("<"))
            {
                throw new Exception("Intervals API returned HTML; invalid credentials or endpoint.");
            }

            // Ensure success
            activeProjectsResp.EnsureSuccessStatusCode();
            billableProjectsResp.EnsureSuccessStatusCode();
            nonBillableProjectsResp.EnsureSuccessStatusCode();
            activeClientsResp.EnsureSuccessStatusCode();
            timeEntriesResp.EnsureSuccessStatusCode();

            var p = JsonDocument.Parse(activeProjJson);
            var b = JsonDocument.Parse(billableProjJson);
            var nb = JsonDocument.Parse(nonBillableProjJson);
            var c = JsonDocument.Parse(clientsJson);
            var t = JsonDocument.Parse(timeJson);

            int GetCount(JsonDocument doc, string objName)
            {
                if (doc.RootElement.TryGetProperty("listcount", out var count))
                    return count.GetInt32();

                if (doc.RootElement.TryGetProperty(objName, out var arr))
                    return arr.GetArrayLength();

                return 0;
            }

            var dashboard = new IntervalsDashboardDto
            {
                ActiveProjects = GetCount(p, "project"),
                BillableCount = GetCount(b, "project"),
                NonBillableCount = GetCount(nb, "project"),
                ActiveClients = GetCount(c, "client"),
            };

            return dashboard;
        }
    }
}
