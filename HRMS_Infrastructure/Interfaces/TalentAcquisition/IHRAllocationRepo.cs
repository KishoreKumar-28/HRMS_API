using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface IHRAllocationRepo
    {

        Task<(IEnumerable<Hrallocation> Allocations, int TotalCount)> GetAllocationListAsync(
      Guid companyId,
      short? branchId = null,
      int? allocationId = null,
      int? mrfId = null,
      int? allocatedTo = null,
      bool? isActive = null,
      int pageNo = 1,
      int pageSize = 10,
      string? searchText = null,
      CancellationToken ct = default);

        Task<Hrallocation?> GetByIdAsync(int allocationId, CancellationToken ct = default);

        Task SaveAsync(Hrallocation entity, CancellationToken ct = default);
        Task<bool> IsMrfAlreadyAssignedAsync(int mrfId, CancellationToken ct = default);
        Task UpdateAsync(Hrallocation entity, CancellationToken ct = default);

        Task DeleteAsync(Hrallocation entity, CancellationToken ct = default);
        Task<(IEnumerable<Hrallocation>, int)> GetAllocationsForUserAsync(
       int loggedUserId,
       int? allocationId,
       int pageNo,
       int pageSize,
       string? searchText = null,
       CancellationToken ct = default);
        Task<bool> ExistsByMrfAndCreatedByAsync(
            int mrfId,
            int createdBy,
            CancellationToken ct = default);
    }
}

