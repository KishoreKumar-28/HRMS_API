using HRMS_Domain.Models.DTOs.Probation;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IEmployeeProbationService
    {
        Task CreateAsync(ProbationCreateDto dto, int createdBy, CancellationToken ct);
        Task HrApproveAsync(ProbationHrApprovalDto dto, int hrId, CancellationToken ct);
        Task ManagerDecisionAsync(ProbationManagerDecisionDto dto, int managerId, CancellationToken ct);

        Task<EmployeeProbation?> GetByIdAsync(int id, CancellationToken ct);
        Task<IEnumerable<EmployeeProbation>> GetHrPendingAsync(CancellationToken ct);
        Task<IEnumerable<EmployeeProbation>> GetManagerPendingAsync(int managerId, CancellationToken ct);
        Task<ProbationDashboardCountDto> GetDashboardCountsAsync(
     int? managerId,
     CancellationToken ct);

        Task AutoTriggerProbationExpirationsAsync(CancellationToken ct);


    }

}
