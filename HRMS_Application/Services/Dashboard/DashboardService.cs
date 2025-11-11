using HRMS_Application.Interfaces.Dashboard;
using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Dashboard;

namespace HRMS_Application.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        /// <inheritdoc />
        public async Task<DashboardResponseDto> GetDashboardAsync(CurrentUserAccessor user, CancellationToken ct)
        {
            var companyId = user.CompanyId();
            StrategyMetricsDto? strategyMetrics = null;

            var summary = await _dashboardRepository.GetSummaryAsync(companyId, ct);
            var genderDistribution = await _dashboardRepository.GetGenderDistributionAsync(companyId, ct);
            var leaveByDepartment = await _dashboardRepository.GetLeaveByDepartmentAsync(companyId, ct);
            var skillsMatrix = await _dashboardRepository.GetSkillsMatrixAsync(companyId, ct);
            var contractTypes = await _dashboardRepository.GetContractTypeDistributionAsync(companyId, ct);
            var workforceFlow = await _dashboardRepository.GetMonthlyWorkforceFlowAsync(companyId, ct);
            var headcountTrend = await _dashboardRepository.GetMonthlyHeadcountTrendAsync(companyId, ct);

            if (user.Roles.Contains("CEO"))
            {
                strategyMetrics = await _dashboardRepository.GetStrategyMetricsAsync(companyId, ct);
            }

            return new DashboardResponseDto
            {
                Summary = summary,
                GenderDistribution = genderDistribution,
                LeaveByDepartment = leaveByDepartment,
                SkillsMatrix = skillsMatrix,
                ContractTypes = contractTypes,
                WorkforceFlow = workforceFlow,
                HeadcountTrend = headcountTrend,
                StrategyMetrics = strategyMetrics
            };
        }
    }
}
