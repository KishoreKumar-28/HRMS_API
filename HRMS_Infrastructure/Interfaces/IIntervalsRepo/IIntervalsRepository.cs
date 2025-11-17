using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.IIntervalsRepo
{
    /// <summary>
    /// Repository interface for accessing Intervals API related data.
    /// </summary>
    public interface IIntervalsRepository
    {
        /// <summary>
        /// Retrieves the decoded token for a specific company and branch.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="branchId">The identifier of the branch.</param>
        /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
        /// <returns>
        /// A <see cref="Task{TResult}"/> representing the asynchronous operation,
        /// containing the decoded token as a string, or <c>null</c> if not found.
        /// </returns>
        Task<string?> GetDecodedTokenAsync(Guid companyId, short branchId, CancellationToken cancellationToken = default);
    }
}
