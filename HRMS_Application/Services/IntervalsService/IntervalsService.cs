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
        private readonly IntervalsApiSettings _settings;

        public IntervalsService(
            HttpClient httpClient,
            IIntervalsRepository repository,
            IOptions<IntervalsApiSettings> settings)
        {
            _httpClient = httpClient;
            _repository = repository;
            _settings = settings.Value;
        }

        // ------------------ AUTH ------------------
        private async Task SetAuthHeaderAsync(Guid companyId, short branchId)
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

        // ------------------ DASHBOARD ------------------
        public async Task<IntervalsDashboardDto> GetDashboardSummaryAsync(Guid companyId, short branchId)
        {
            await SetAuthHeaderAsync(companyId, branchId);

            string baseUrl = _settings.BaseUrl.TrimEnd('/');

            // Fetch all API responses
            var projectResp = await _httpClient.GetAsync($"{baseUrl}/project?active=true");
            var personResp = await _httpClient.GetAsync($"{baseUrl}/person/");
            var taskResp = await _httpClient.GetAsync($"{baseUrl}/task/");
            var clientResp = await _httpClient.GetAsync($"{baseUrl}/client?active=true");
            var timeResp = await _httpClient.GetAsync($"{baseUrl}/time/");

            string projectJson = await projectResp.Content.ReadAsStringAsync();
            string personJson = await personResp.Content.ReadAsStringAsync();
            string taskJson = await taskResp.Content.ReadAsStringAsync();
            string clientJson = await clientResp.Content.ReadAsStringAsync();
            string timeJson = await timeResp.Content.ReadAsStringAsync();

            using var projDoc = JsonDocument.Parse(projectJson);
            using var personDoc = JsonDocument.Parse(personJson);
            using var taskDoc = JsonDocument.Parse(taskJson);
            using var clientDoc = JsonDocument.Parse(clientJson);
            using var timeDoc = JsonDocument.Parse(timeJson);

            // ---------------- PROJECT TYPES ----------------
            var projectType = new Dictionary<long, bool>();

            if (projDoc.RootElement.TryGetProperty("project", out var projArr))
            {
                foreach (var p in projArr.EnumerateArray())
                {
                    string idStr = p.GetProperty("id").GetString();
                    if (!long.TryParse(idStr, out long projectId))
                        continue;

                    bool isBillable = p.GetProperty("billable").GetString() == "t";
                    projectType[projectId] = isBillable;
                }
            }

            int activeProjects = projectType.Count;
            int billableProjects = projectType.Count(x => x.Value);
            int nonBillableProjects = projectType.Count(x => !x.Value);

            // ---------------- ACTIVE PERSONS ----------------
            var persons = new HashSet<long>();

            if (personDoc.RootElement.TryGetProperty("person", out var personArr))
            {
                foreach (var p in personArr.EnumerateArray())
                {
                    if (p.GetProperty("active").GetString() == "t")
                    {
                        string idStr = p.GetProperty("id").GetString();
                        if (long.TryParse(idStr, out long personId))
                            persons.Add(personId);
                    }
                }
            }

            // ---------------- TASK ASSIGNMENTS ----------------
            var personProjects = new Dictionary<long, HashSet<long>>();

            if (taskDoc.RootElement.TryGetProperty("task", out var taskArr))
            {
                foreach (var t in taskArr.EnumerateArray())
                {
                    if (!t.TryGetProperty("personid", out var personElem)) continue;
                    if (!t.TryGetProperty("projectid", out var projectElem)) continue;

                    string personStr = personElem.GetString();
                    string projectStr = projectElem.GetString();

                    if (!long.TryParse(personStr, out long personId)) continue;
                    if (!long.TryParse(projectStr, out long projectId)) continue;

                    if (!projectType.ContainsKey(projectId)) continue;

                    if (!personProjects.ContainsKey(personId))
                        personProjects[personId] = new HashSet<long>();

                    personProjects[personId].Add(projectId);
                }
            }

            int billableResources = 0;
            int nonBillableResources = 0;

            foreach (var personId in persons)
            {
                if (!personProjects.ContainsKey(personId))
                    continue;

                var assignedProjects = personProjects[personId];
                bool isBillable = assignedProjects.Any(pid => projectType[pid]);

                if (isBillable)
                    billableResources++;
                else
                    nonBillableResources++;
            }

            // ---------------- ACTIVE CLIENTS ----------------
            int activeClients = clientDoc.RootElement.TryGetProperty("listcount", out var cl)
                ? cl.GetInt32()
                : 0;

            // ---------------- MONTHLY SUMMARY ----------------
            var monthSummary = new Dictionary<string, MonthlySummaryDto>();

            // Initialize all 12 months
            string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

            foreach (var m in months)
            {
                monthSummary[m] = new MonthlySummaryDto
                {
                    Month = m,
                    BillableCount = 0,
                    NonBillableCount = 0
                };
            }

            // Fill based on time entries
            if (timeDoc.RootElement.TryGetProperty("time", out var timeArr))
            {
                foreach (var t in timeArr.EnumerateArray())
                {
                    if (!t.TryGetProperty("projectid", out var projElem)) continue;
                    if (!t.TryGetProperty("date", out var dateElem)) continue;

                    string projIdStr = projElem.GetString();
                    string dateStr = dateElem.GetString();

                    if (!long.TryParse(projIdStr, out long projectId)) continue;
                    if (!DateTime.TryParse(dateStr, out DateTime entryDate)) continue;

                    if (!projectType.ContainsKey(projectId)) continue;

                    string month = entryDate.ToString("MMM");

                    bool isBillable = projectType[projectId];

                    if (isBillable)
                        monthSummary[month].BillableCount++;
                    else
                        monthSummary[month].NonBillableCount++;
                }
            }

            // Calculate ratios
            foreach (var m in monthSummary.Values)
            {
                int total = m.BillableCount + m.NonBillableCount;

                if (total == 0)
                {
                    m.BillableRatio = 0;
                    m.NonBillableRatio = 0;
                }
                else
                {
                    m.BillableRatio = (m.BillableCount * 100) / total;
                    m.NonBillableRatio = (m.NonBillableCount * 100) / total;
                }
            }

            // ---------------- RETURN ----------------
            return new IntervalsDashboardDto
            {
                ActiveProjects = activeProjects,
                BillableProjects = billableProjects,
                NonBillableProjects = nonBillableProjects,
                ActiveClients = activeClients,
                ResourcesInProjects = persons.Count,
                BillableResources = billableResources,
                NonBillableResources = nonBillableResources,
                PerMonthResourceSummary = monthSummary
            };
        }
    }
}
