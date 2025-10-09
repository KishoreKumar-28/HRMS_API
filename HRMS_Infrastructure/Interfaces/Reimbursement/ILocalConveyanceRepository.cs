using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface ILocalConveyanceRepository
    {
        Task<LocalConveyance?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(IEnumerable<LocalConveyance> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            LocalConveyanceQueryParameters queryParams,
            CancellationToken cancellationToken = default);
        Task<int> CreateAsync(LocalConveyance entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(LocalConveyance entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default);
        Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default);
        Task<List<LocalConveyance>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default);

        Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default);
    }
}
