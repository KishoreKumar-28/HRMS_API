using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IPreofferEmployeeDetail
    {
        Task<long> AddAsync(PreofferEmployeeDetail entity, CancellationToken ct = default);
        Task<bool> ExistsByTempUserIdAsync(int tempUserId, CancellationToken ct = default);
        Task<PersonalDatum?> GetByIdAsync(int userId, CancellationToken ct);
        Task<PreofferEmployeeDetail?> GetByTempUserIdAsync(int tempUserId, CancellationToken ct = default);
        Task<TempUser?> GetTempUserByIdAsync(int userId, CancellationToken ct);
        Task UpdateAsync(PreofferEmployeeDetail entity, CancellationToken ct = default);
        Task<PagedResult<JoiningQueryResult>> GetJoiningTodayAndFuturePagedAsync(
            int loggedUserId,
            DateTime today,
            int acceptedStatusId,
            string? searchText,
            int pageNo,
            int pageSize,
            string sortOrder,
            CancellationToken ct);

        /// <summary>
        /// Gets a paginated list of Pre-Offer/Post-Offer letters with filtering support
        /// </summary>
        /// <param name="candidateId">Optional filter by candidate ID</param>
        /// <param name="tempUserId">Optional filter by temporary user ID</param>
        /// <param name="employeeId">Optional filter by permanent employee ID (User ID)</param>
        /// <param name="companyId">Optional filter by company ID</param>
        /// <param name="searchText">Optional search text for candidate name or position</param>
        /// <param name="pageNo">Page number (1-based)</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="sortOrder">Sort order: "asc" or "desc"</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Paginated list of pre-offer letter details</returns>
        Task<PagedResult<PreofferLetterListDto>> GetPreofferLettersPagedAsync(
            int? candidateId,
            int? tempUserId,
            int? employeeId,
            Guid? companyId,
            string? searchText,
            int pageNo,
            int pageSize,
            string sortOrder,
            CancellationToken ct);

    }
}
