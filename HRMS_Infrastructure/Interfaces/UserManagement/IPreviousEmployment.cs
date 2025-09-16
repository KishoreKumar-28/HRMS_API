using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IPreviousEmployment
    {
        Task<IEnumerable<PreviousEmployment>> GetAsync(int? userId, int? roleId, int? designationId, bool? isActive, CancellationToken ct);
        Task AddAsync(PreviousEmployment entity, CancellationToken ct);
        Task UpdateAsync(PreviousEmployment entity, CancellationToken ct);
        Task<PreviousEmployment?> GetByIdAsync(int id, CancellationToken ct);
        Task DeleteAsync(EmployeeFamily entity, CancellationToken ct = default);
    }
}
