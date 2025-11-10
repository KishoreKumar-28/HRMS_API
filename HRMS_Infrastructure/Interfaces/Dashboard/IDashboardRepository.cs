using HRMS_Domain.Models.DTOs.Dashboard;

namespace HRMS_Infrastructure.Interfaces.Dashboard
{
    public interface IDashboardRepository
    {
        Task<SummaryDto> GetSummaryAsync(Guid companyId, CancellationToken ct);
        Task<List<GenderDistributionDto>> GetGenderDistributionAsync(Guid companyId, CancellationToken ct);
        Task<List<DepartmentLeaveDto>> GetLeaveByDepartmentAsync(Guid companyId, CancellationToken ct);
        Task<StrategyMetricsDto> GetStrategyMetricsAsync(Guid companyId, CancellationToken ct);
    }
}
