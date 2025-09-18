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
        Task<IReadOnlyList<EmployeeAttendancePolicy>> ListAsync(
            int userId, bool? isActive, CancellationToken ct = default);

        Task<EmployeeAttendancePolicy?> GetAsync(
            int id, CancellationToken ct = default);

        Task<EmployeeAttendancePolicy> CreateAsync(
            EmployeeAttendancePolicy entity, CancellationToken ct = default);

        Task<EmployeeAttendancePolicy> UpdateAsync(
            EmployeeAttendancePolicy entity, CancellationToken ct = default);

        Task DeleteAsync(
            EmployeeAttendancePolicy entity, CancellationToken ct = default);
    }
}
