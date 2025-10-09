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
        Task DeleteEmployeeReference(int referenceId, int userId, string reasonText, CancellationToken cancellationToken = default);
        Task UpdateEmployeeReferenceStatus(int referenceId, int statusId, int userId, CancellationToken cancellationToken = default);

        Task<PagedResult<EmployeeReferenceGetDto>> GetEmployeeReferencesAsync(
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
