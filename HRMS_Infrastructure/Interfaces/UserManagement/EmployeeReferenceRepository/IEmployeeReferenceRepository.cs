using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserManagement.EmployeeReferenceRepository
{
    public interface IEmployeeReferenceRepository
    {
        Task<EmployeeReference?> GetByIdAsync(int referenceId, CancellationToken ct = default);       
        Task AddAsync(EmployeeReference entity, CancellationToken ct = default);
        Task UpdateAsync(EmployeeReference entity, CancellationToken ct = default);
        Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default);
        Task<Status?> GetStatusByIdAsync(int statusId, CancellationToken ct = default);
        Task<(IEnumerable<EmployeeReference> Items, int TotalCount)> GetByUserAsync(
            int userId,
            int? referenceId = null,
            int? targetUserId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            Guid? companyId = null,
            short? branchId = null,
            CancellationToken ct = default);
    }
}
