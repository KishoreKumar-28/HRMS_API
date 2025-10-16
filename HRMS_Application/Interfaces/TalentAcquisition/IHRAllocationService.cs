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
    public interface IHRAllocationService
    {
        Task<PagedResult<HrallocationDto>> GetAllocationListAsync(
       Guid companyId,
       short? branchId = null,
       int pageNo = 1,
       int pageSize = 10,
       int? allocationId = null,
       int? mrfId = null,
       int? allocatedTo = null,
       bool? isActive = null,
       string? searchText = null,
       CancellationToken ct = default);

        Task<bool> CreateAllocationAsync(HrallocationInDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> UpdateAllocationAsync(HrallocationInDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> DeleteAllocationAsync(int allocationId, int loggedInUserId, CancellationToken ct = default);
        Task<PagedResult<AllocationWithMrfDto>> GetAllocationsForUserAsync(
        int loggedUserId,
        int? allocationId,
        int pageNo,
        int pageSize,
        string? searchText = null,
        CancellationToken ct = default);

    }
}
