using HRMS_Domain.Models.DTOs.TalentAcquisition;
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
        Task<PagedResult<MrfMasterDto>> GetMrfMastersAsync(
            int? mrfId, bool? isActive, int pageNo, int pageSize, CancellationToken ct);
        Task UpdateMrfStatusAsync(int mrfId, int statusId, int loggedInUserId, CancellationToken ct);
        Task<bool> CreateMrfMasterAsync(MrfMasterInDto dto, int loggedInUserId, CancellationToken ct);

        Task<bool> UpdateMrfMasterAsync(UpdateMrfMasterInDto dto, int loggedInUserId, CancellationToken ct);

        Task<bool> DeleteMrfMasterAsync(int mrfId, int loggedInUserId, CancellationToken ct);
        Task<PagedResult<MrfMasterDto>> GetAllMrfsWithHrvpAndCeoStatusAsync(
      Guid companyId,
      short? branchId,
      int? mrfId,
      int? statusId,
      int pageNo,
      int pageSize,
      CancellationToken ct = default);
        Task<PagedResult<MrfMasterDto>> GetApprovedMrfByCeoAsync(
     Guid companyId,
     short? branchId,
     int? mrfId,
     int? statusId,
     int pageNo,
     int pageSize,
     CancellationToken ct = default);
    }
}
