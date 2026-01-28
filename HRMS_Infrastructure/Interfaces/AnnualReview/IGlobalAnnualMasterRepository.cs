using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;

namespace HRMS_Infrastructure.Interfaces.AnnualReview
{
    public interface IGlobalAnnualMasterRepository
    {
        Task<List<GlobalAnnualMaster>> GetTabsAsync(Guid companyId, int? id, CancellationToken ct);
        Task AddTabAsync(GlobalAnnualMaster tab, CancellationToken ct);
        Task UpdateTabAsync(GlobalAnnualMaster tab, Guid companyId, CancellationToken ct);
        Task DeleteTabAsync(int id, Guid companyId, int userId, CancellationToken ct);
    }
}
