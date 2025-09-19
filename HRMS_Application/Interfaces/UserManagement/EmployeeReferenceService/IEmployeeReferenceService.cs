using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService
{
    public interface IEmployeeReferenceService
    {
        Task AddEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken cancellationToken = default);
        Task<PagedResult<EmployeeReferenceGetDto>> GetEmployeeReferences(
        int userId,
        int? referenceId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);
        Task DeleteEmployeeReference(int referenceId, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeReferenceStatus(int referenceId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<HRMS_Domain.Models.Entity.EmployeeReference>> GetEmployeeReferenceByStatus(int? referenceId, int statusId, int userId, CancellationToken cancellationToken = default);
    }
}
