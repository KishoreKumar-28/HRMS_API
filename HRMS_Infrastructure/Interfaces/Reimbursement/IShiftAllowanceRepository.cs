using HRMS_Domain.Models.Entity;

public interface IShiftAllowanceRepository
{
    Task<ShiftAllowance?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ShiftAllowance>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(ShiftAllowance entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(ShiftAllowance entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default);
    Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default);
    Task<List<ShiftAllowance>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default);
    Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default);
}
