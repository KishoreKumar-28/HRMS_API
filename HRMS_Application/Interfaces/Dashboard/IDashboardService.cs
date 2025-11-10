using HRMS_Domain.Models.DTOs.Dashboard;
using System.Security.Claims;

namespace HRMS_Application.Interfaces.Dashboard
{
    public interface IDashboardService
    {
        Task<DashboardResponseDto> GetDashboardAsync(Guid companyId, ClaimsPrincipal user, CancellationToken ct);
    }
}
