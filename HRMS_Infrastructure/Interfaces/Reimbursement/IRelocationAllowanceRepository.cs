using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface IRelocationAllowanceRepository
    {
        Task<RelocationAllowance?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(IEnumerable<RelocationAllowance> Items, int TotalCount)> GetAllAsync(
                Guid companyId,
                string? searchBillNo,
                int pageNumber,
                int pageSize,
                CancellationToken cancellationToken = default); Task<int> CreateAsync(RelocationAllowance entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(RelocationAllowance entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default);
        Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default);
        Task<List<RelocationAllowance>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default);

        Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default);
        IQueryable<RelocationAllowance> Query();

    }
}
