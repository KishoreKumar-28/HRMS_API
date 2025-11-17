using HRMS_Domain.Models.DTOs.Intervals;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.IIntervals
{
    public interface IIntervalsService
    {
        /// <summary>
        /// Retrieves a dashboard summary from the Intervals API for a given company and branch.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="branchId">The identifier of the branch.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>An <see cref="IntervalsDashboardDto"/> containing dashboard metrics.</returns>
        Task<IntervalsDashboardDto> GetDashboardSummaryAsync(Guid companyId, short branchId, CancellationToken cancellationToken = default);
    }
}
