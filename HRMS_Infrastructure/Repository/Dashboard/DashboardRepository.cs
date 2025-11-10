using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Infrastructure.Interfaces.Dashboard;

namespace HRMS_Infrastructure.Repository.Dashboard
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly HRMSDbContext _context;

        public DashboardRepository(HRMSDbContext context)
        {
            _context = context;
        }
        public Task<List<GenderDistributionDto>> GetGenderDistributionAsync(Guid companyId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<List<DepartmentLeaveDto>> GetLeaveByDepartmentAsync(Guid companyId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<StrategyMetricsDto> GetStrategyMetricsAsync(Guid companyId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<SummaryDto> GetSummaryAsync(Guid companyId, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
