using HRMS_Application.Interfaces.IIntervals;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Intervals;
using HRMS_Infrastructure.Interfaces.IIntervalsRepo;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace HRMS_Application.Services.Intervals
{
    public class IntervalsService : IIntervalsService
    {
        private readonly HttpClient _httpClient;
        private readonly IIntervalsRepository _repository;
        private readonly string _baseUrl;
        private readonly ILogger<IntervalsService> _logger;

        public IntervalsService(
            HttpClient httpClient,
            IIntervalsRepository repository,
            IOptions<IntervalsApiSettings> settings,
            ILogger<IntervalsService> logger)
        {
            _httpClient = httpClient;
            _repository = repository;
            _baseUrl = settings.Value.BaseUrl?.TrimEnd('/') + "/";
            _logger = logger;
        }

        private async Task SetAuthHeaderAsync(Guid companyId, short branchId, CancellationToken cancellationToken)
        {
            var plainToken = await _repository.GetDecodedTokenAsync(companyId, branchId);

            if (string.IsNullOrEmpty(plainToken))
                throw new Exception("Invalid or missing Intervals token.");

            string credentials = $"{plainToken}:{plainToken}";
            string encodedAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", encodedAuth);

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        /// <inheritdoc />
        public async Task<IntervalsDashboardDto> GetDashboardSummaryAsync(Guid companyId, short branchId, CancellationToken cancellationToken = default)
        {
            await SetAuthHeaderAsync(companyId, branchId, cancellationToken);

            _logger.LogInformation("Fetching dashboard data from Intervals API...");

            var activeProjectsTask = _httpClient.GetAsync($"{_baseUrl}project?active=true", cancellationToken);
            var billableProjectsTask = _httpClient.GetAsync($"{_baseUrl}project?active=true&billable=true", cancellationToken);
            var nonBillableProjectsTask = _httpClient.GetAsync($"{_baseUrl}project?active=true&billable=false", cancellationToken);
            var activeClientsTask = _httpClient.GetAsync($"{_baseUrl}client?active=true", cancellationToken);
            var timeEntriesTask = _httpClient.GetAsync($"{_baseUrl}time/", cancellationToken);

            await Task.WhenAll(activeProjectsTask, billableProjectsTask, nonBillableProjectsTask, activeClientsTask, timeEntriesTask);

            _logger.LogInformation("All API responses received.");

            var activeProjectsResp = await activeProjectsTask;
            var billableProjectsResp = await billableProjectsTask;
            var nonBillableProjectsResp = await nonBillableProjectsTask;
            var activeClientsResp = await activeClientsTask;
            var timeEntriesResp = await timeEntriesTask;

            activeProjectsResp.EnsureSuccessStatusCode();
            billableProjectsResp.EnsureSuccessStatusCode();
            nonBillableProjectsResp.EnsureSuccessStatusCode();
            activeClientsResp.EnsureSuccessStatusCode();
            timeEntriesResp.EnsureSuccessStatusCode();

            var p = JsonDocument.Parse(await activeProjectsResp.Content.ReadAsStringAsync(cancellationToken));
            var b = JsonDocument.Parse(await billableProjectsResp.Content.ReadAsStringAsync(cancellationToken));
            var nb = JsonDocument.Parse(await nonBillableProjectsResp.Content.ReadAsStringAsync(cancellationToken));
            var c = JsonDocument.Parse(await activeClientsResp.Content.ReadAsStringAsync(cancellationToken));
            var t = JsonDocument.Parse(await timeEntriesResp.Content.ReadAsStringAsync(cancellationToken));

            int GetCount(JsonDocument doc, string objName)
            {
                if (doc.RootElement.TryGetProperty("listcount", out var count))
                    return count.GetInt32();

                return doc.RootElement.TryGetProperty(objName, out var arr)
                    ? arr.GetArrayLength()
                    : 0;
            }

            HashSet<string> billableUsers = new();
            HashSet<string> nonBillableUsers = new();

            if (t.RootElement.TryGetProperty("time", out var timeArray))
            {
                foreach (var entry in timeArray.EnumerateArray())
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    string firstname = entry.GetProperty("firstname").GetString();
                    string lastname = entry.GetProperty("lastname").GetString();
                    string fullName = $"{firstname} {lastname}".Trim();

                    string isBillable = entry.GetProperty("billable").GetString();

                    if (isBillable == "t")
                    {
                        billableUsers.Add(fullName);
                        nonBillableUsers.Remove(fullName);
                    }
                    else
                    {
                        if (!billableUsers.Contains(fullName))
                            nonBillableUsers.Add(fullName);
                    }
                }
            }

            _logger.LogInformation($"Billable Users: {billableUsers.Count}, Non-Billable Users: {nonBillableUsers.Count}");

            var dashboard = new IntervalsDashboardDto
            {
                ActiveProjects = GetCount(p, "project"),
                BillableCount = GetCount(b, "project"),
                NonBillableCount = GetCount(nb, "project"),
                ActiveClients = GetCount(c, "client"),
                BillableUsers = billableUsers.Count,
                NonBillableUsers = nonBillableUsers.Count
            };

            _logger.LogInformation("Dashboard data processing completed.");

            return dashboard;
        }
    }
}
