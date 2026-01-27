using HRMS_Domain.Models.DTOs.AppraisalCycle;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.AppraisalCycle
{
    public interface IUserAppraisalCycleService
    {
        Task<List<EligibleEmployeeDto>> GetEligibleEmployeesAsync(Guid companyId, CancellationToken ct);
        Task AssignCycleToEmployeesAsync(AssignAppraisalCycleDto dto, int hrUserId, CancellationToken ct);
        Task<AssignedUserPagedDto> GetAssignedUsersForCycleAsync(int cycleId, Guid companyId, string? search, int pageNo, int pageSize, CancellationToken ct);
    }
}
