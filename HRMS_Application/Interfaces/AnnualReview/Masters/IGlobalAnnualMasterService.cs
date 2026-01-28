using HRMS_Domain.Models.DTOs.AnnualReview.Masters;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.AnnualReview.Masters
{
    public interface IGlobalAnnualMasterService
    {
        Task<List<GlobalAnnualMasterDto>> GetTabsAsync(Guid companyId, int? id, CancellationToken ct);
        Task<int> CreateTabAsync(GlobalAnnualMasterCreateDto dto, int userId, CancellationToken ct);
        Task UpdateTabAsync(GlobalAnnualMasterUpdateDto dto, int userId, CancellationToken ct);
        Task DeleteTabAsync(int id, Guid companyId, int userId, CancellationToken ct);
    }
}
