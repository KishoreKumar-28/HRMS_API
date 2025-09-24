using HRMS_Domain.Models.DTOs.Reimbursement;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Reimbursement
{
    public interface IReimbursementService
    {
        Task<int> CreateAsync(ReimbursementDto dto, int userId, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, ReimbursementDto dto, int userId, CancellationToken cancellationToken = default);

        Task<ReimbursementDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default);

        Task<IEnumerable<ReimbursementDto>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default);

        Task<IEnumerable<ReimbursementDto>> GetPendingReimbursementsAsync(int userId, int role, CancellationToken cancellationToken = default); // New method for pending reimbursements

        Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default);
    }
}
