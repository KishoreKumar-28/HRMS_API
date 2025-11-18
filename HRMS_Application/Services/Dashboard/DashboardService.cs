using HRMS_Application.Interfaces.Dashboard;
using HRMS_Application.Interfaces.IIntervals;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Dashboard;
using Microsoft.Extensions.Options;

namespace HRMS_Application.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;
        private readonly IIntervalsService _intervalsService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public DashboardService(IDashboardRepository dashboardRepository, IIntervalsService intervalsService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _dashboardRepository = dashboardRepository ?? throw new ArgumentNullException(nameof(dashboardRepository));
            _intervalsService = intervalsService ?? throw new ArgumentNullException(nameof(intervalsService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(permissions));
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

                var summary = await _dashboardRepository.GetSummaryAsync(companyId, ct, yearFilter);
                var genderDistribution = await _dashboardRepository.GetGenderDistributionAsync(companyId, ct, yearFilter);
                var leaveByDepartment = await _dashboardRepository.GetLeaveByDepartmentAsync(companyId, ct, yearFilter);
                var skillsMatrix = await _dashboardRepository.GetSkillsMatrixAsync(companyId, ct, yearFilter);
                var contractTypes = await _dashboardRepository.GetContractTypeDistributionAsync(companyId, ct, yearFilter);
                var workforceFlow = await _dashboardRepository.GetMonthlyWorkforceFlowAsync(companyId, ct, yearFilter);
                var headcountTrend = await _dashboardRepository.GetMonthlyHeadcountTrendAsync(companyId, ct, yearFilter);
                var monthlyBillableVsNonBillable = isExecutive
                    ? await _dashboardRepository.GetMonthlyBillableVsNonBillablesAsync(companyId, ct, yearFilter)
                    : null;

                var myintervalsData = await _intervalsService.GetDashboardSummaryAsync(companyId, branchId, ct);

                summary.ActiveProjects = myintervalsData.ActiveProjects;
                summary.ActiveClients = myintervalsData.ActiveClients;
                summary.BillableResources = myintervalsData.BillableUsers;
                summary.NonBillableResources = myintervalsData.NonBillableUsers;
                summary.ResourcesInProjects = myintervalsData.BillableCount + myintervalsData.NonBillableCount;

                if (!isExecutive)
                {
                    summary.TotalMrf = null;
                    summary.MrfOpen = null;
                    summary.MrfClosed = null;
                    summary.BillableResources = null;
                    summary.NonBillableResources = null;
                    summary.ResourcesInProjects = null;
                    summary.ActiveProjects= null;
                    summary.ActiveClients= null;

                }

                AppLogger.Info($"GetDashboardAsync(year) completed for CompanyId: {user.CompanyId()}, Year: {year}");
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
                var summary = await _dashboardRepository.GetSummaryAsync(companyId, ct, yearFilter);
                var genderDistribution = await _dashboardRepository.GetGenderDistributionAsync(companyId, ct, yearFilter);
                var leaveByDepartment = await _dashboardRepository.GetLeaveByDepartmentAsync(companyId, ct, yearFilter);
                var skillsMatrix = await _dashboardRepository.GetSkillsMatrixAsync(companyId, ct, yearFilter);
                var contractTypes = await _dashboardRepository.GetContractTypeDistributionAsync(companyId, ct, yearFilter);
                var workforceFlow = await _dashboardRepository.GetMonthlyWorkforceFlowAsync(companyId, ct, yearFilter);
                var headcountTrend = await _dashboardRepository.GetMonthlyHeadcountTrendAsync(companyId, ct, yearFilter);
                var monthlyBillableVsNonBillable = isExecutive
                    ? await _dashboardRepository.GetMonthlyBillableVsNonBillablesAsync(companyId, ct, yearFilter)
                    : null;
                var myintervalsData = await _intervalsService.GetDashboardSummaryAsync(companyId, branchId, ct);
                summary.ActiveProjects = myintervalsData.ActiveProjects;
                summary.ActiveClients = myintervalsData.ActiveClients;
                summary.BillableResources = myintervalsData.BillableUsers;
                summary.NonBillableResources = myintervalsData.NonBillableUsers;
                summary.ResourcesInProjects = myintervalsData.BillableCount + myintervalsData.NonBillableCount;
                if (!isExecutive)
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
                AppLogger.Info($"BuildDashboardResponse completed for CompanyId: {companyId}, Year: {year}");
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
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in BuildDashboardResponse: {ex.Message}", ex);
                throw;
            }
        }
    }
}
