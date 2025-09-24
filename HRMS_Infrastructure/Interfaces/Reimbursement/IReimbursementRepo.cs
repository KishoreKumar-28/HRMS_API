using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface IReimbursementRepository
    {
        Task<int> CreateAsync(HRMS_Domain.Models.Entity.Reimbursement reimbursement, CancellationToken cancellationToken = default);

        Task UpdateAsync(HRMS_Domain.Models.Entity.Reimbursement reimbursement, CancellationToken cancellationToken = default);

        Task<HRMS_Domain.Models.Entity.Reimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<IEnumerable<HRMS_Domain.Models.Entity.Reimbursement>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default);

        Task<IEnumerable<HRMS_Domain.Models.Entity.Reimbursement>> GetPendingReimbursementsAsync(int userId, string role, CancellationToken cancellationToken = default); // New method for pending reimbursements

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<IQueryable<HRMS_Domain.Models.Entity.Reimbursement>> QueryAsync(CancellationToken ct);
    }
}
