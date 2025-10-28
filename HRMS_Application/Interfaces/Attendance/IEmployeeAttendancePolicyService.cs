using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IEmployeeAttendancePolicyService
    {
        Task<PagedResult<EmployeeAttendancePolicyDto>> ListAsync(
            int? userId,
            Guid companyId,
            short branchId,
            bool? isActive,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default);

        Task<IReadOnlyList<EmployeeAttendancePolicyDto>> CreateAsync(
            EmployeeAttendancePolicyCreateDto dto,
            int createdBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default);

        Task<EmployeeAttendancePolicyDto> UpdateAsync(
            int id,
            EmployeeAttendancePolicyUpdateDto dto,
            int editedBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default);

        Task DeleteAsync(
            int id,
            int editedBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default);

        Task ActivateAsync(
            int id,
            bool active,
            int editedBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default);
    }
}
