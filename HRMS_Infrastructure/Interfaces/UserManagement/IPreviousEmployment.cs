using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IPreviousEmployment
    {
        Task<(IEnumerable<PreviousEmployment> PreviousEmployments, int TotalCount)> GetAsync(
      int? userId = null,
      int? roleId = null,
      int? designationId = null,
      bool? isActive = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default);
        Task AddAsync(PreviousEmployment entity, CancellationToken ct);
        Task UpdateAsync(PreviousEmployment entity, CancellationToken ct);
        Task<PreviousEmployment?> GetByIdAsync(int id, CancellationToken ct);
        Task DeleteAsync(EmployeeFamily entity, CancellationToken ct = default);
        Task<List<PreviousEmployment>> GetByUserIdAsync(int userId, CancellationToken ct);
    }
}
