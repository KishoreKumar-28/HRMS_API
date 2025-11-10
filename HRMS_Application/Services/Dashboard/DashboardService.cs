using HRMS_Application.Interfaces.Dashboard;
using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Infrastructure.Interfaces.Dashboard;
using System.Security.Claims;

namespace HRMS_Application.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;
        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public Task<DashboardResponseDto> GetDashboardAsync(Guid companyId, ClaimsPrincipal user, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
