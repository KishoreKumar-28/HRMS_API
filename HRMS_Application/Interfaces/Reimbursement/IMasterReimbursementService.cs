using HRMS_Domain.Models.DTOs.Reimbursement;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Reimbursement
{
    public interface IMasterReimbursementService
    {
        Task<int> CreateAsync(ReimbursementMasterDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, ReimbursementMasterDto dto, Guid companyId, int userId, CancellationToken cancellationToken = default);
        Task<ReimbursementMasterDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ReimbursementMasterDto>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default);
    }
}
