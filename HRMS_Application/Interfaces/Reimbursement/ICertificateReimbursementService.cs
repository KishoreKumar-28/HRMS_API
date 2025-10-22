using HRMS_Domain.Models.DTOs.Reimbursement;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Reimbursement
{
    public interface ICertificateReimbursementService
    {
        Task<int> CreateAsync(CertificateReimbursementDto dto, int userId, Guid companyId, short branchId, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, CertificateReimbursementDto dto, int userId, CancellationToken cancellationToken = default);

        Task<CertificateReimbursementDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default);

        Task<(IEnumerable<CertificateReimbursementDto> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            string? searchTerm,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default);

        Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default);

        Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default);

        Task<IEnumerable<CertificateReimbursementDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default);

        Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken = default);

        Task<int> GetCurrentStatusIdAsync(int id, CancellationToken cancellationToken = default);

        Task UpdateStatusAsync(int id, int newStatusId, int approvedByUserId, CancellationToken cancellationToken = default);
       
        Task<int> GetCreatorReportingToAsync(int reimbursementId, CancellationToken cancellationToken);


    }
}
