using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Pagination;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IEmployeeFamilyService
    {
        Task<PagedResult<EmployeeFamilyDto>> GetEmployeeFamiliesAsync(
       int? userId = null,
       bool? isActive = null,
       int pageNo = 1,
       int pageSize = 10,
       CancellationToken ct = default);
        Task<bool> CreateEmployeeFamilyAsync(EmployeeFamilyInDto dto, int userIdFromToken, CancellationToken ct = default);
        Task<bool> UpdateEmployeeFamilyAsync(EmployeeFamilyUpdateDto dto, int userIdFromToken, CancellationToken ct = default);
        Task<bool> DeleteEmployeeFamilyAsync(int familyId, int deletedBy, string reasonText, CancellationToken ct = default);
    }
}
