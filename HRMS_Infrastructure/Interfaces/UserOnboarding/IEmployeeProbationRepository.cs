using HRMS_Domain.Models.DTOs.Probation;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    /// <summary>
    /// Defines persistence operations for probation workflow.
    /// </summary>
    /// <summary>
    /// Defines database operations for employee probation.
    /// </summary>
    public interface IEmployeeProbationRepository
    {
        Task CreateAsync(EmployeeProbation entity, CancellationToken ct);
        Task<EmployeeProbation?> GetByIdAsync(int id, CancellationToken ct);
        Task<EmployeeProbation?> GetByUserIdAsync(int userId, CancellationToken ct);
        Task UpdateAsync(EmployeeProbation entity, CancellationToken ct);

        Task<IEnumerable<EmployeeProbation>> GetHrPendingAsync(int pendingStatusId, CancellationToken ct);
        Task<IEnumerable<EmployeeProbation>> GetManagerPendingAsync(
            int managerId,
            int pendingStatusId,
            int approvedStatusId,
            CancellationToken ct);

        Task<IEnumerable<EmployeeProbation>> GetDueForAutoTriggerAsync(
            DateOnly today,
            int pendingStatusId,
            CancellationToken ct);
        Task<ProbationDashboardCountDto> GetDashboardCountsAsync(
            int? managerId,
            int pendingId,
            int approvedId,
            int rejectedId,
            int onHoldId,
            int confirmedId,
            CancellationToken ct);

    }

}
