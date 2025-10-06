using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceDeviceRepository
    {
        Task<IReadOnlyList<AttendanceDevice>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<AttendanceDevice?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(string deviceName, int? excludeId = null, CancellationToken ct = default);
        Task<AttendanceDevice> CreateAsync(AttendanceDevice entity, string reason, int userId, CancellationToken ct = default);
        Task<AttendanceDevice> UpdateAsync(AttendanceDevice oldEntity, AttendanceDevice newEntity, string reason, int userId, CancellationToken ct = default);
        Task ActivateAsync(AttendanceDevice oldEntity, AttendanceDevice newEntity, string reason, int userId, CancellationToken ct = default);
        Task DeleteAsync(AttendanceDevice oldEntity, AttendanceDevice newEntity, string reason, int userId, CancellationToken ct = default);
    }
}
