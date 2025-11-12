using HRMS_Application.Interfaces.IIntervals;
using HRMS_Domain.Models.DTOs.Intervals;
using HRMS_Infrastructure.Interfaces.IIntervalsRepo;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace HRMS_Application.Services.Intervals
{
    public class IntervalsService : IIntervalsService
    {
        private readonly HttpClient _httpClient;
        private readonly IIntervalsRepository _repository;
        private const string BaseUrl = "https://api.myintervals.com/";

        public IntervalsService(HttpClient httpClient, IIntervalsRepository repository)
        {
            _httpClient = httpClient;
            _repository = repository;
        }

        /// <summary>
        /// Sets the authorization header for Intervals API requests
        /// </summary>
        private async Task SetAuthHeaderAsync(Guid companyId, short branchId)
        {
            var plainToken = await _repository.GetDecodedTokenAsync(companyId, branchId);
            if (string.IsNullOrEmpty(plainToken))
                throw new Exception("Invalid or missing Intervals token.");

            string username = "8jfpmd6xomd";

            string credentials = $"{username}:{plainToken}";

            string encodedAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", encodedAuth);
        }

        /// <summary>
        /// Fetches dashboard metrics from Intervals API
        /// </summary>
        public async Task<IntervalsDashboardDto> GetDashboardSummaryAsync(Guid companyId, short branchId)
        {
            await SetAuthHeaderAsync(companyId, branchId);

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var activeProjectsResponse = await _httpClient.GetAsync($"{BaseUrl}project?active=true");

            var billableProjectsResponse = await _httpClient.GetAsync($"{BaseUrl}project?active=true&billable=true");

            var nonBillableProjectsResponse = await _httpClient.GetAsync($"{BaseUrl}project?active=true&billable=false");

            var activeClientsResponse = await _httpClient.GetAsync($"{BaseUrl}client?active=true");

            var timeEntriesResponse = await _httpClient.GetAsync($"{BaseUrl}time/");

            var projectsJson = await activeProjectsResponse.Content.ReadAsStringAsync();
            var billableProjectsJson = await billableProjectsResponse.Content.ReadAsStringAsync();
            var nonBillableProjectsJson = await nonBillableProjectsResponse.Content.ReadAsStringAsync();
            var clientsJson = await activeClientsResponse.Content.ReadAsStringAsync();
            var timeJson = await timeEntriesResponse.Content.ReadAsStringAsync();

            if (projectsJson.TrimStart().StartsWith("<") ||
                clientsJson.TrimStart().StartsWith("<") ||
                timeJson.TrimStart().StartsWith("<"))
            {
                Console.WriteLine("❌ Intervals API returned HTML response. Likely invalid credentials or endpoint.");
                Console.WriteLine("Projects Response: " + projectsJson.Substring(0, Math.Min(300, projectsJson.Length)));
                throw new Exception("Intervals API returned HTML. Check your Intervals username/token or endpoint URL.");
            }

            activeProjectsResponse.EnsureSuccessStatusCode();
            billableProjectsResponse.EnsureSuccessStatusCode();
            nonBillableProjectsResponse.EnsureSuccessStatusCode();
            activeClientsResponse.EnsureSuccessStatusCode();
            timeEntriesResponse.EnsureSuccessStatusCode();

            using var projectDoc = JsonDocument.Parse(projectsJson);
            using var billableProjectDoc = JsonDocument.Parse(billableProjectsJson);
            using var nonBillableProjectDoc = JsonDocument.Parse(nonBillableProjectsJson);
            using var clientDoc = JsonDocument.Parse(clientsJson);
            using var timeDoc = JsonDocument.Parse(timeJson);

            int activeProjects = 0;
            if (projectDoc.RootElement.TryGetProperty("listcount", out JsonElement projCount))
                activeProjects = projCount.GetInt32();
            else if (projectDoc.RootElement.TryGetProperty("project", out JsonElement projArr))
                activeProjects = projArr.GetArrayLength();

            int activeClients = 0;
            if (clientDoc.RootElement.TryGetProperty("listcount", out JsonElement cliCount))
                activeClients = cliCount.GetInt32();
            else if (clientDoc.RootElement.TryGetProperty("client", out JsonElement cliArr))
                activeClients = cliArr.GetArrayLength();

            int billableProjects = 0;
            if (billableProjectDoc.RootElement.TryGetProperty("listcount", out JsonElement billProjCount))
                billableProjects = billProjCount.GetInt32();
            else if (billableProjectDoc.RootElement.TryGetProperty("project", out JsonElement billProjArr))
                billableProjects = billProjArr.GetArrayLength();

            int nonBillableProjects = 0;
            if (nonBillableProjectDoc.RootElement.TryGetProperty("listcount", out JsonElement nonBillProjCount))
                nonBillableProjects = nonBillProjCount.GetInt32();
            else if (nonBillableProjectDoc.RootElement.TryGetProperty("project", out JsonElement nonBillProjArr))
                nonBillableProjects = nonBillProjArr.GetArrayLength();

            int billableHours = 0, nonBillableHours = 0;
            if (timeDoc.RootElement.TryGetProperty("time", out var timeEntries))
            {
                foreach (var entry in timeEntries.EnumerateArray())
                {
                    bool isBillable = entry.TryGetProperty("isbillable", out var val) && val.GetBoolean();
                    if (isBillable)
                        billableHours++;
                    else
                        nonBillableHours++;
                }
            }

            int totalProjectUsers = 0;
            if (projectDoc.RootElement.TryGetProperty("project", out var projectsArray))
            {
                foreach (var proj in projectsArray.EnumerateArray())
                {
                    if (!proj.TryGetProperty("projectid", out var projectIdEl))
                        continue;

                    int projectId = projectIdEl.GetInt32();

                    var projUsersResp = await _httpClient.GetAsync($"{BaseUrl}projectpersonnel/?projectid={projectId}");
                    var projUsersJson = await projUsersResp.Content.ReadAsStringAsync();

                    if (projUsersJson.TrimStart().StartsWith("<"))
                    {
                        Console.WriteLine($"⚠️ Skipping project {projectId}, Intervals returned HTML error.");
                        continue;
                    }

                    projUsersResp.EnsureSuccessStatusCode();

                    using var projUsersDoc = JsonDocument.Parse(projUsersJson);
                    if (projUsersDoc.RootElement.TryGetProperty("projectpersonnel", out var users))
                        totalProjectUsers += users.GetArrayLength();
                }
            }

            return new IntervalsDashboardDto
            {
                ActiveProjects = activeProjects,
                ActiveClients = activeClients,
                //TotalProjectUsers = totalProjectUsers,
                BillableCount = billableProjects,
                NonBillableCount = nonBillableProjects
            };
        }
    }
}
