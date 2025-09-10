using HRMS_Domain.Models.DTOs.UserManagement;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IEmployeeFamilyService
    {
        Task<IEnumerable<EmployeeFamilyDto>> GetEmployeeFamiliesAsync(
            int? userId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreateEmployeeFamilyAsync(
            EmployeeFamilyInDto dto,
            int userIdFromToken,
            CancellationToken ct = default);

        Task<bool> UpdateEmployeeFamilyAsync(
            EmployeeFamilyUpdateDto dto,
            int userIdFromToken,
            CancellationToken ct = default);

        Task<bool> DeleteEmployeeFamilyAsync(
            int familyId,
            int deletedBy,
            string reasonText,
            CancellationToken ct = default);
    }
}
