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
        Task<(IReadOnlyList<AttendanceDevice> Items, int TotalCount)> ListAsync(
            bool? isActive,
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default);
        Task<AttendanceDevice?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(string name, int deviceTypeId, int? excludeId = null, CancellationToken ct = default);
        Task<AttendanceDevice> CreateAsync(AttendanceDevice entity, string reason, int createdBy, CancellationToken ct = default);
        Task<AttendanceDevice> UpdateAsync(AttendanceDevice entity, object oldSnapshot, string reason, int editedBy, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, string reason, int editedBy, CancellationToken ct = default);
    }
}
