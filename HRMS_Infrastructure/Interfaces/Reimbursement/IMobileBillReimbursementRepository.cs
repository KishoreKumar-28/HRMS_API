using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface IMobileBillReimbursementRepository
    {
        Task<MobileBillReimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(MobileBillReimbursement entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(MobileBillReimbursement entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        
        Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken = default);
        
        Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default);
        
        Task<List<MobileBillReimbursement>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default);

        Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);
        
        Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default);
        
        Task<(IEnumerable<MobileBillReimbursement> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            string? searchBillNo = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default
        );
        
        IQueryable<MobileBillReimbursement> Query();

        Task<int> GetCreatorReportingToAsync(int reimbursementId, CancellationToken cancellationToken = default);
    }
}
