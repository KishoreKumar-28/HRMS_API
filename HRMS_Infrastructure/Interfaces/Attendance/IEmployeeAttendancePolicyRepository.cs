using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IEmployeeAttendancePolicyRepository
    {
        Task<PagedResult<EmployeeAttendancePolicy>> ListAsync(
            int? userId,
            Guid companyId,
            short branchId,
            bool? isActive,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default);

        Task<IReadOnlyList<EmployeeAttendancePolicy>> CreateBulkAsync(
            EmployeeAttendancePolicyCreateDto dto,
            int createdBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default);

        Task<EmployeeAttendancePolicy> UpdateAsync(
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
