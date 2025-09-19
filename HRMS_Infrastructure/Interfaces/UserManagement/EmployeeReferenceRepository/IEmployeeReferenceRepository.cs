using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserManagement.EmployeeReferenceRepository
{
    public interface IEmployeeReferenceRepository
    {
        Task<EmployeeReference?> GetByIdAsync(int referenceId, CancellationToken ct = default);
        Task<(IEnumerable<EmployeeReference> Items, int TotalCount)> GetByUserAsync(
        int userId,
        int? referenceId = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken ct = default);
        Task<IEnumerable<EmployeeReference>> GetByStatusAsync(int statusId, int? referenceId = null, int? userId = null, CancellationToken ct = default);
        Task AddAsync(EmployeeReference entity, CancellationToken ct = default);
        Task UpdateAsync(EmployeeReference entity, CancellationToken ct = default);
        Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default);
    }
}
