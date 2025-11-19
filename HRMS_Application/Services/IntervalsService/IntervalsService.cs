using HRMS_Application.Interfaces.IIntervals;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Intervals;
using HRMS_Domain.Utilities.Logging;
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

        public IntervalsService(
            HttpClient httpClient,
            IIntervalsRepository repository,
            IOptions<IntervalsApiSettings> settings)
        {
            _httpClient = httpClient;
            _repository = repository;
            _baseUrl = settings.Value.BaseUrl?.TrimEnd('/') + "/";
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
        public async Task<IntervalsDashboardDto> GetDashboardSummaryAsync(
      Guid companyId,
      short branchId,
      CancellationToken cancellationToken = default)
        {
            await SetAuthHeaderAsync(companyId, branchId, cancellationToken);

            AppLogger.Info("Fetching dashboard data from Intervals API...");

            var activeProjectsTask = _httpClient.GetAsync($"{_baseUrl}project?active=true", cancellationToken);
            var billableProjectsTask = _httpClient.GetAsync($"{_baseUrl}project?active=true&billable=true", cancellationToken);
            var nonBillableProjectsTask = _httpClient.GetAsync($"{_baseUrl}project?active=true&billable=false", cancellationToken);
            var activeClientsTask = _httpClient.GetAsync($"{_baseUrl}client?active=true", cancellationToken);

            await Task.WhenAll(activeProjectsTask, billableProjectsTask, nonBillableProjectsTask, activeClientsTask);

            var p = JsonDocument.Parse(await activeProjectsTask.Result.Content.ReadAsStringAsync(cancellationToken));
            var b = JsonDocument.Parse(await billableProjectsTask.Result.Content.ReadAsStringAsync(cancellationToken));
            var nb = JsonDocument.Parse(await nonBillableProjectsTask.Result.Content.ReadAsStringAsync(cancellationToken));
            var c = JsonDocument.Parse(await activeClientsTask.Result.Content.ReadAsStringAsync(cancellationToken));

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

            Dictionary<string, HashSet<string>> monthlyBillable = new();
            Dictionary<string, HashSet<string>> monthlyNonBillable = new();

            int year = DateTime.UtcNow.Year;

            for (int month = 1; month <= 12; month++)
            {
                string from = new DateTime(year, month, 1).ToString("yyyy-MM-dd");
                string to = new DateTime(year, month, DateTime.DaysInMonth(year, month)).ToString("yyyy-MM-dd");

                string monthKey = $"{year}-{month:00}";

                monthlyBillable[monthKey] = new();
                monthlyNonBillable[monthKey] = new();

                string url = $"{_baseUrl}time?datebegin={from}&dateend={to}";
                var resp = await _httpClient.GetAsync(url, cancellationToken);
                resp.EnsureSuccessStatusCode();

                var json = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(cancellationToken));

                if (!json.RootElement.TryGetProperty("time", out var entries))
                    continue;

                foreach (var entry in entries.EnumerateArray())
                {
                    string firstname = entry.GetProperty("firstname").GetString();
                    string lastname = entry.GetProperty("lastname").GetString();
                    string fullName = $"{firstname} {lastname}".Trim();
                    string isBillable = entry.GetProperty("billable").GetString();

                    if (isBillable == "t")
                    {
                        billableUsers.Add(fullName);
                        nonBillableUsers.Remove(fullName);
                        monthlyBillable[monthKey].Add(fullName);
                    }
                    else
                    {
                        if (!billableUsers.Contains(fullName))
                            nonBillableUsers.Add(fullName);

                        monthlyNonBillable[monthKey].Add(fullName);
                    }
                }
            }

            var monthlyBillableCount = monthlyBillable.ToDictionary(x => x.Key, x => x.Value.Count);
            var monthlyNonBillableCount = monthlyNonBillable.ToDictionary(x => x.Key, x => x.Value.Count);


            List<MonthlyBillableVsNonBillableDto> monthlyFinal = new();

            foreach (var kv in monthlyBillableCount)
            {
                string monthKey = kv.Key;
                int billCount = kv.Value;
                int nonBillCount = monthlyNonBillableCount[monthKey];

                int total = billCount + nonBillCount;

                double billRatio = total == 0 ? 0 : Math.Round((double)billCount / total * 100, 2);
                double nonBillRatio = total == 0 ? 0 : Math.Round((double)nonBillCount / total * 100, 2);

                string monthName = new DateTime(year, int.Parse(monthKey.Split('-')[1]), 1)
                                        .ToString("MMM");

                monthlyFinal.Add(new MonthlyBillableVsNonBillableDto
                {
                    Month = monthName,
                    BillableCount = billCount,
                    BillableRatio = billRatio,
                    NonBillableCount = nonBillCount,
                    NonBillableRatio = nonBillRatio
                });
            }

            return new IntervalsDashboardDto
            {
                ActiveProjects = GetCount(p, "project"),
                BillableCount = GetCount(b, "project"),
                NonBillableCount = GetCount(nb, "project"),
                ActiveClients = GetCount(c, "client"),

                BillableUsers = billableUsers.Count,
                NonBillableUsers = nonBillableUsers.Count,

                MonthlyBillableVsNonBillable = monthlyFinal
            };
        }



    }
}
