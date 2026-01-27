using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.AppraisalCycle
{
    public interface IUserAppraisalCycleRepository
    {
        Task<List<User>> GetEligibleEmployeesAsync(Guid companyId, CancellationToken ct);
        Task<List<UserAppraisalCycle>> GetActiveMappingsForUsersAsync(List<int> userIds, CancellationToken ct);
        Task AddUserAppraisalCyclesBulkAsync(List<UserAppraisalCycle> mappings, CancellationToken ct);
        Task UpdateUserAppraisalCyclesBulkAsync(List<UserAppraisalCycle> mappings, CancellationToken ct);
        Task<(List<UserAppraisalCycle> Items, int TotalCount)> GetAssignedUsersAsync(int cycleId, Guid companyId, string? search, int pageNo, int pageSize, CancellationToken ct);
    }
}
