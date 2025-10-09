using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface IDataReimbursementRepository
    {
        Task<DataReimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(IEnumerable<DataReimbursement> Items, int TotalCount)> GetAllAsync(Guid companyId, ReimbursementQueryParameters queryParams, CancellationToken cancellationToken);
        Task<int> CreateAsync(DataReimbursement entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(DataReimbursement entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default);
        Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default);
        Task<List<DataReimbursement>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default);

        Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default);
    }
}
