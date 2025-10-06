using HRMS_Domain.Models.DTOs.Reimbursement;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Reimbursement
{
    public interface IMasterReimbursementService
    {
        Task<int> CreateAsync(ReimbursementMasterDto dto, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, ReimbursementMasterDto dto, CancellationToken cancellationToken = default);
        Task<ReimbursementMasterDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<ReimbursementMasterDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
