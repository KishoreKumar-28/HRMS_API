using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface IMRFRepo
    {
        Task SaveAsync(MrfstatusHistory entity, CancellationToken ct);
        Task<bool> HasUserAlreadyActedAsync(int mrfId, int approvedBy, CancellationToken ct = default);
        Task<User?> GetCeoUserAsync(Guid companyId, CancellationToken ct = default);
        Task<string> GetUserNameByIdAsync(int userId, CancellationToken ct);
        Task<(IEnumerable<Mrfmaster>, int)> GetMrfStatusSummaryAsync(
       int? mrfId,
       bool? isActive,
       int pageNo,
       int pageSize,
       int loggedInUserId,
       string? searchText, 
       CancellationToken ct);

        Task<Mrfmaster?> GetByIdAsync(int mrfId, CancellationToken ct);

        Task SaveAsync(Mrfmaster entity, CancellationToken ct);


        Task UpdateAsync(Mrfmaster entity, CancellationToken ct);
        Task<PagedResult<Mrfmaster>> GetApprovedMrfByHrvpAndCeoAsync(
    Guid companyId,
    short? branchId,
    int? mrfId,
    int? statusId,
    string? searchText, // <-- new
    int pageNo,
    int pageSize,
    CancellationToken ct = default);
        Task<PagedResult<Mrfmaster>> GetApprovedMrfByCeoAsync(
      Guid companyId,
      short? branchId,
      int? mrfId,
      int? statusId,
      string? searchText, // <-- new
      int pageNo,
      int pageSize,
      CancellationToken ct = default);
        Task<IEnumerable<Mrfmaster>> GetAllMrfsWithStatusHistoriesAsync(CancellationToken ct = default);
        Task<string?> GetHrManagerEmailAsync(Guid companyId, CancellationToken ct);
        Task<int?> GetUserIdByEmailAsync(string email, CancellationToken ct);
        Task<string?> GetUserRoleNameAsync(int userId, CancellationToken ct);
        Task<bool> IsCeoApprovedAsync(int mrfId, CancellationToken ct);
        Task<IList<User>> GetHRUsersAsync(Guid companyId,short branchId, CancellationToken ct = default);
        Task<bool> HasUserAlreadyApproveRejectAsync(int mrfId, int approvedBy, CancellationToken ct = default);
        Task<List<short>> GetHRRoleIdsAsync(Guid companyId, CancellationToken ct = default);
        Task<List<short>> GetCEORoleIdsAsync(Guid companyId, CancellationToken ct = default);
        Task<int?> GetUserRoleIdAsync(int userId, CancellationToken ct);
        Task<string> GetUserEmailByIdAsync(int userId, CancellationToken ct);
    }
}
