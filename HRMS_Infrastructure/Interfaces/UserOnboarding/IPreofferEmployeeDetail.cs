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

    }
}
