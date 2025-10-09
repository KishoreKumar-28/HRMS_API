using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface ICertificateReimbursementRepository
    {
        Task<CertificateReimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<(IEnumerable<CertificateReimbursement> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            string? searchTerm,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<int> CreateAsync(CertificateReimbursement entity, CancellationToken cancellationToken = default);

        Task UpdateAsync(CertificateReimbursement entity, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken = default);

        Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default);

        Task<List<CertificateReimbursement>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default);

        Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);

        Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default);
    }
}
