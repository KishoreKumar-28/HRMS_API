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

            // Retrieve various dashboard data
            StrategyMetricsDto strategyMetricsData = new();

            var summaryData = await _dashboardRepository.GetSummaryAsync(companyId, ct);
            var genderDistributionData = await _dashboardRepository.GetGenderDistributionAsync(companyId, ct);
            var leaveByDepartmentData = await _dashboardRepository.GetLeaveByDepartmentAsync(companyId, ct);

            if (user.Roles.Contains("CEO"))
            {
                strategyMetricsData = await _dashboardRepository.GetStrategyMetricsAsync(companyId, ct);

                // add a mock strategyMetricsData
                strategyMetricsData = new StrategyMetricsDto
                {
                    MrfOpen = 15,
                    MrfClosed = 10,
                    BillableResources = 50,
                    NonBillableResources = 20,
                    SkillsMatrix = new()
                    {
                        new() { Skill = "C#", EmployeesCount = 30 },
                        new() { Skill = "Java", EmployeesCount = 20 },
                        new() { Skill = "Python", EmployeesCount = 15 },
                        new() { Skill = "JavaScript", EmployeesCount = 25 }
                    }
                };
            }

            return new DashboardResponseDto
            {
                Summary = summaryData,
                GenderDistribution = genderDistributionData,
                LeaveByDepartment = leaveByDepartmentData,
                StrategyMetrics = strategyMetricsData
            };
        }
    }
}
