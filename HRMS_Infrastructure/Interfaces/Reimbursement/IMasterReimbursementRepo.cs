using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface IMasterReimbursementRepo
    {
        Task<int> AddAsync(ReimbursementMaster entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(ReimbursementMaster entity, CancellationToken cancellationToken = default);
        Task<ReimbursementMaster?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ReimbursementMaster>> GetAllByCompanyAsync(Guid companyId, CancellationToken cancellationToken = default);
        Task DeleteAsync(ReimbursementMaster entity, CancellationToken cancellationToken = default);
    }
}
