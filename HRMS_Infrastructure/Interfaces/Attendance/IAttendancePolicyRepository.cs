using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendancePolicyRepository
    {
        Task<IReadOnlyList<AttendancePolicy>> ListAsync(Guid companyId, short branchId, bool? isActive, string? q, CancellationToken ct = default);
        Task<AttendancePolicy?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(Guid companyId, short branchId, string name, int? excludeId = null, CancellationToken ct = default);
        Task<AttendancePolicy> CreateAsync(AttendancePolicy entity, string reason, int userId, CancellationToken ct = default);
        Task<AttendancePolicy> UpdateAsync(AttendancePolicy oldEntity, AttendancePolicy newEntity, string reason, int userId, CancellationToken ct = default);
        Task ActivateAsync(AttendancePolicy oldEntity, AttendancePolicy newEntity, string reason, int userId, CancellationToken ct = default);
        Task DeleteAsync(AttendancePolicy oldEntity, AttendancePolicy newEntity, string reason, int userId, CancellationToken ct = default);
    }
}
