using HRMS_Application.Interfaces.Dashboard;
using HRMS_Application.Interfaces.IIntervals;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Dashboard;
using Microsoft.Extensions.Options;
using System.Reflection;
using IntervalsDto = HRMS_Domain.Models.DTOs.Intervals.MonthlyBillableVsNonBillableDto;
using DashboardDto = HRMS_Domain.Models.DTOs.Dashboard.MonthlyBillableVsNonBillableDto;
using HRMS_Application.Interfaces.Utility;

namespace HRMS_Application.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;
        private readonly IIntervalsService _intervalsService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;
        private readonly ICacheService _cacheService;

        // Cache key constants
        private const string CacheKeyPrefix = "Dashboard";

        // Cache duration - 5 minutes for dashboard data
        private static readonly TimeSpan DashboardCacheDuration = TimeSpan.FromMinutes(5);

        public DashboardService(IDashboardRepository dashboardRepository, IIntervalsService intervalsService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions, ICacheService cacheService)
        {
            _dashboardRepository = dashboardRepository ?? throw new ArgumentNullException(nameof(dashboardRepository));
            _intervalsService = intervalsService ?? throw new ArgumentNullException(nameof(intervalsService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(permissions));
            _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        }

        /// <inheritdoc />
        public async Task<DashboardResponseDto> GetDashboardAsync(CurrentUserAccessor user, CancellationToken ct)
        {
            AppLogger.Info($"GetDashboardAsync started for CompanyId: {user.CompanyId()}");
            try
            {
                var result = await GetDashboardAsync(user, ct, 0);
                AppLogger.Info($"GetDashboardAsync completed for CompanyId: {user.CompanyId()}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetDashboardAsync: {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<DashboardResponseDto> GetDashboardAsync(CurrentUserAccessor user, CancellationToken ct, int year = 0)
        {
            AppLogger.Info($"GetDashboardAsync(year) started for CompanyId: {user.CompanyId()}, Year: {year}");
            try
            {
                var loggedInUserId = user.UserIdInt();
                var companyId = user.CompanyId();
                var branchId = (short)user.BranchId();
                var isExecutive = await _user.HasPermissionAsync(loggedInUserId, _permissions.DashboardPermissions.ViewDashboardExecutive);
                int? yearFilter = year > 0 ? year : null;

                // Generate unique cache key based on company, year, executive status, and branch
                var cacheKey = BuildDashboardCacheKey(companyId, yearFilter, isExecutive, branchId);

                // Try to get from cache first
                var cachedDashboard = await _cacheService.GetAsync<DashboardResponseDto>(cacheKey);
                if (cachedDashboard != null)
                {
                    AppLogger.Info($"[CACHE HIT] Dashboard data returned from cache for CompanyId: {companyId}, Year: {year}, " +
                                 $"CacheKey: {cacheKey}, CacheExpiry: {DashboardCacheDuration.TotalMinutes} minutes");
                    return cachedDashboard;
                }

                AppLogger.Info($"[CACHE MISS] Dashboard data not found in cache. Fetching from repository for CompanyId: {companyId}, " +
                             $"Year: {year}, CacheKey: {cacheKey}");

                // Cache miss - fetch data from repository
                var summary = await _dashboardRepository.GetSummaryAsync(companyId, ct, yearFilter);
                var genderDistribution = await _dashboardRepository.GetGenderDistributionAsync(companyId, ct, yearFilter);
                var leaveByDepartment = await _dashboardRepository.GetLeaveByDepartmentAsync(companyId, ct, yearFilter);
                var skillsMatrix = await _dashboardRepository.GetSkillsMatrixAsync(companyId, ct, yearFilter);
                var contractTypes = await _dashboardRepository.GetContractTypeDistributionAsync(companyId, ct, yearFilter);
                var workforceFlow = await _dashboardRepository.GetMonthlyWorkforceFlowAsync(companyId, ct, yearFilter);
                var headcountTrend = await _dashboardRepository.GetMonthlyHeadcountTrendAsync(companyId, ct, yearFilter);

                List<MonthlyBillableVsNonBillableDto>? monthlyBillableVsNonBillable = null;

                if (isExecutive)
                {
                    // Fetch intervals summary only for executives and guard against null
                    var myintervalsData = await _intervalsService.GetDashboardSummaryAsync(companyId, branchId, ct);

                    // Map intervals DTO list to dashboard DTO list safely
                    monthlyBillableVsNonBillable = MapMonthlyBillableVsNonBillable(myintervalsData?.MonthlyBillableVsNonBillable);

                    // Assign summary fields only if intervals returned data
                    if (myintervalsData != null)
                    {
                        summary.ActiveProjects = myintervalsData.ActiveProjects;
                        summary.ActiveClients = myintervalsData.ActiveClients;
                        summary.BillableResources = myintervalsData.BillableUsers;
                        summary.NonBillableResources = myintervalsData.NonBillableUsers;
                        summary.ResourcesInProjects = myintervalsData.BillableCount + myintervalsData.NonBillableCount;
                    }
                    else
                    {
                        // If intervals data is unexpectedly null, ensure executive-only fields are null to avoid leaking stale data
                        ClearExecutiveMetrics(summary);
                    }
                }
                else
                {
                    // Non-executives must not see executive-only metrics
                    ClearExecutiveMetrics(summary);
                }

                var dashboardResponse = new DashboardResponseDto
                {
                    Summary = summary,
                    GenderDistribution = genderDistribution,
                    LeaveByDepartment = leaveByDepartment,
                    SkillsMatrix = skillsMatrix,
                    ContractTypes = contractTypes,
                    WorkforceFlow = workforceFlow,
                    HeadcountTrend = headcountTrend,
                    BillableVsNonBillable = monthlyBillableVsNonBillable
                };

                // Store in cache
                await _cacheService.SetAsync(cacheKey, dashboardResponse, DashboardCacheDuration);
                var expiryTime = DateTime.UtcNow.Add(DashboardCacheDuration);
                AppLogger.Info($"[CACHE SET] Dashboard data cached for CompanyId: {companyId}, Year: {year}, " +
                             $"CacheKey: {cacheKey}, ExpiryDuration: {DashboardCacheDuration.TotalMinutes} minutes, " +
                             $"ExpiresAt: {expiryTime:yyyy-MM-dd HH:mm:ss} UTC");

                AppLogger.Info($"GetDashboardAsync(year) completed for CompanyId: {user.CompanyId()}, Year: {year}");
                return dashboardResponse;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetDashboardAsync(year): {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc/>
        public async Task<YearlyDashboardComparisonDto> GetFilteredDashboardDataAsync(CurrentUserAccessor user, DashboardFilterRequestDto filter, CancellationToken ct)
        {
            AppLogger.Info($"GetFilteredDashboardDataAsync started for CompanyId: {user.CompanyId()}, Year: {filter.RequestedYear}");
            try
            {
                var loggedInUserId = user.UserIdInt();
                var companyId = user.CompanyId();
                var isExecutive = await _user.HasPermissionAsync(loggedInUserId, _permissions.DashboardPermissions.ViewDashboardExecutive);

                var branchId = (short)user.BranchId();

                var currentData = await BuildDashboardResponse(companyId, filter.RequestedYear, isExecutive, branchId, ct);
                DashboardResponseDto? comparisonData = null;
                if (filter.CompareWithYear.HasValue)
                {
                    comparisonData = await BuildDashboardResponse(companyId, filter.CompareWithYear.Value, isExecutive, branchId, ct);
                }
                AppLogger.Info($"GetFilteredDashboardDataAsync completed for CompanyId: {user.CompanyId()}, Year: {filter.RequestedYear}");
                return new YearlyDashboardComparisonDto
                {
                    Year = filter.RequestedYear,
                    CurrentData = currentData,
                    YearCompared = filter.CompareWithYear,
                    ComparisonData = comparisonData
                };
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetFilteredDashboardDataAsync: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Builds a dashboard response containing summary and analytical data for the specified company and year.
        /// Uses caching to improve performance.
        /// </summary>
        /// <remarks>Certain executive-level metrics are included in the response only if <paramref
        /// name="isExecutive"/> is <see langword="true"/>.</remarks>
        /// <param name="companyId">The unique identifier of the company for which the dashboard data is retrieved.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <param name="year">The year for which dashboard data is requested. Specify a value greater than zero to filter by year;
        /// otherwise, all available data is included.</param>
        /// <param name="branchId">The unique identifier of the branch for which the dashboard data is retrieved.</param>
        /// <param name="isExecutive">Indicates whether the requesting user has executive-level access. If <see langword="true"/>, additional executive
        /// data is included in the response.</param>
        /// <returns>A <see cref="DashboardResponseDto"/> containing summary statistics and analytical data for the specified
        /// company and year.</returns>
        private async Task<DashboardResponseDto> BuildDashboardResponse(Guid companyId, int year, bool isExecutive, short branchId, CancellationToken ct)
        {
            AppLogger.Info($"BuildDashboardResponse started for CompanyId: {companyId}, Year: {year}");
            try
            {
                int? yearFilter = year > 0 ? year : null;

                // Generate unique cache key
                var cacheKey = BuildDashboardCacheKey(companyId, yearFilter, isExecutive, branchId);

                // Use GetOrSetAsync pattern for automatic cache-or-fetch
                var dashboardResponse = await _cacheService.GetOrSetAsync(
                    cacheKey,
                    async () =>
                    {
                        AppLogger.Info($"[CACHE MISS] BuildDashboardResponse - Fetching data from repository for CompanyId: {companyId}, " +
                                     $"Year: {year}, CacheKey: {cacheKey}");

                        var summary = await _dashboardRepository.GetSummaryAsync(companyId, ct, yearFilter);
                        var genderDistribution = await _dashboardRepository.GetGenderDistributionAsync(companyId, ct, yearFilter);
                        var leaveByDepartment = await _dashboardRepository.GetLeaveByDepartmentAsync(companyId, ct, yearFilter);
                        var skillsMatrix = await _dashboardRepository.GetSkillsMatrixAsync(companyId, ct, yearFilter);
                        var contractTypes = await _dashboardRepository.GetContractTypeDistributionAsync(companyId, ct, yearFilter);
                        var workforceFlow = await _dashboardRepository.GetMonthlyWorkforceFlowAsync(companyId, ct, yearFilter);
                        var headcountTrend = await _dashboardRepository.GetMonthlyHeadcountTrendAsync(companyId, ct, yearFilter);

                        List<MonthlyBillableVsNonBillableDto>? monthlyBillableVsNonBillable = null;

                        if (isExecutive)
                        {
                            // Get monthly billable vs non-billable for executives
                            monthlyBillableVsNonBillable = await _dashboardRepository.GetMonthlyBillableVsNonBillablesAsync(companyId, ct, yearFilter);

                            // Get intervals summary and assign executive fields safely
                            var myintervalsData = await _intervalsService.GetDashboardSummaryAsync(companyId, branchId, ct);
                            if (myintervalsData != null)
                            {
                                summary.ActiveProjects = myintervalsData.ActiveProjects;
                                summary.ActiveClients = myintervalsData.ActiveClients;
                                summary.BillableResources = myintervalsData.BillableUsers;
                                summary.NonBillableResources = myintervalsData.NonBillableUsers;
                                summary.ResourcesInProjects = myintervalsData.BillableCount + myintervalsData.NonBillableCount;
                            }
                            else
                            {
                                // Clear executive-only summary fields if intervals data is not available
                                ClearExecutiveMetrics(summary);
                            }
                        }
                        else
                        {
                            // Non-executive: clear executive-only fields
                            ClearExecutiveMetrics(summary);
                        }

                        var expiryTime = DateTime.UtcNow.Add(DashboardCacheDuration);
                        AppLogger.Info($"[CACHE SET] BuildDashboardResponse - Caching data for CompanyId: {companyId}, Year: {year}, " +
                                     $"CacheKey: {cacheKey}, ExpiryDuration: {DashboardCacheDuration.TotalMinutes} minutes, " +
                                     $"ExpiresAt: {expiryTime:yyyy-MM-dd HH:mm:ss} UTC");

                        return new DashboardResponseDto
                        {
                            Summary = summary,
                            GenderDistribution = genderDistribution,
                            LeaveByDepartment = leaveByDepartment,
                            SkillsMatrix = skillsMatrix,
                            ContractTypes = contractTypes,
                            WorkforceFlow = workforceFlow,
                            HeadcountTrend = headcountTrend,
                            BillableVsNonBillable = monthlyBillableVsNonBillable
                        };
                    },
                    DashboardCacheDuration
                );

                AppLogger.Info($"BuildDashboardResponse completed for CompanyId: {companyId}, Year: {year} " +
                             $"(from cache: {dashboardResponse != null})");
                return dashboardResponse;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in BuildDashboardResponse: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Builds a unique cache key for dashboard data based on the provided parameters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="year">The optional year filter.</param>
        /// <param name="isExecutive">Whether the user has executive access.</param>
        /// <param name="branchId">The branch identifier.</param>
        /// <returns>A unique cache key string.</returns>
        private static string BuildDashboardCacheKey(Guid companyId, int? year, bool isExecutive, short branchId)
        {
            var keyParts = new List<string>
            {
                CacheKeyPrefix,
                companyId.ToString(),
                $"Year:{year?.ToString() ?? "All"}",
                $"Branch:{branchId}",
                $"Executive:{isExecutive}"
            };

            return string.Join(":", keyParts);
        }

        /// <summary>
        /// Clears executive-only metrics from the summary DTO.
        /// </summary>
        /// <param name="summary">The summary DTO to clear executive metrics from.</param>
        private static void ClearExecutiveMetrics(SummaryDto summary)
        {
            summary.TotalMrf = null;
            summary.MrfOpen = null;
            summary.MrfClosed = null;
            summary.BillableResources = null;
            summary.NonBillableResources = null;
            summary.ResourcesInProjects = null;
            summary.ActiveProjects = null;
            summary.ActiveClients = null;
        }

        /// <summary>
        /// Maps a list of interval DTOs to dashboard DTOs by copying public properties with matching names.
        /// Returns null if source list is null.
        /// </summary>
        private static List<DashboardDto>? MapMonthlyBillableVsNonBillable(List<IntervalsDto>? source)
        {
            if (source == null) return null;

            var result = new List<DashboardDto>(source.Count);
            var srcType = typeof(IntervalsDto);
            var destType = typeof(DashboardDto);

            var destProps = destType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                    .Where(p => p.CanWrite)
                                    .ToArray();

            foreach (var s in source)
            {
                var d = Activator.CreateInstance<DashboardDto>();
                foreach (var destProp in destProps)
                {
                    var srcProp = srcType.GetProperty(destProp.Name, BindingFlags.Public | BindingFlags.Instance);
                    if (srcProp == null || !srcProp.CanRead) continue;

                    var srcVal = srcProp.GetValue(s);
                    if (srcVal == null)
                    {
                        destProp.SetValue(d, null);
                        continue;
                    }

                    // If types are assignable, copy directly; otherwise try to convert
                    if (destProp.PropertyType.IsAssignableFrom(srcProp.PropertyType))
                    {
                        destProp.SetValue(d, srcVal);
                    }
                    else
                    {
                        try
                        {
                            var converted = Convert.ChangeType(srcVal, Nullable.GetUnderlyingType(destProp.PropertyType) ?? destProp.PropertyType);
                            destProp.SetValue(d, converted);
                        }
                        catch
                        {
                            // Ignore individual property conversion failures to avoid failing the whole mapping
                        }
                    }
                }
                result.Add(d);
            }

            return result;
        }
    }
}
