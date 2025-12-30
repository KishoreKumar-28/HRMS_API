using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    public interface IMRFService
    {
        Task<PagedResult<MrfStatusSummaryDto>> GetMrfStatusSummaryAsync(
     int? mrfId,
     bool? isActive,
     int pageNo,
     int pageSize,
     int loggedInUserId,
     string? searchText, // <-- new
     CancellationToken ct);
        Task UpdateMrfStatusAsync(UpdateMrfStatusDto dto, int loggedInUserId, CancellationToken ct);
        Task<bool> CreateMrfMasterAsync(MrfMasterInDto dto, int loggedInUserId, CancellationToken ct);

        Task<bool> UpdateMrfMasterAsync(UpdateMrfMasterInDto dto, int loggedInUserId, CancellationToken ct);

        Task<bool> DeleteMrfMasterAsync(int mrfId, int loggedInUserId, CancellationToken ct);
        Task<PagedResult<MrfMasterDto>> GetAllMrfsWithHrvpAndCeoStatusAsync(
      Guid companyId,
      short? branchId,
      int? mrfId,
      int? statusId,
      string? searchText, // <-- new parameter
      int pageNo,
      int pageSize,
      CancellationToken ct = default);
        Task<PagedResult<MrfMasterDto>> GetApprovedMrfByCeoAsync(
      Guid companyId,
      short? branchId,
      int? mrfId,
      int? statusId,
      string? searchText, // <-- new
      int pageNo,
      int pageSize,
      CancellationToken ct = default);
        Task<List<MrfUserDto>> GetHRUsersAsync(Guid companyId, short branchId, CancellationToken ct = default);
    }
}
