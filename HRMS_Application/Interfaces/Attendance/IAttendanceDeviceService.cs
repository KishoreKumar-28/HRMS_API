using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceDeviceService
    {
        Task<IReadOnlyList<AttendanceDeviceOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<AttendanceDeviceOutDto?> GetAsync(int id, CancellationToken ct = default);
        Task<AttendanceDeviceOutDto> CreateAsync(AttendanceDeviceCreateDto dto, int createdBy, string reason, CancellationToken ct = default);
        Task<AttendanceDeviceOutDto> UpdateAsync(int id, AttendanceDeviceUpdateDto dto, int editedBy, string reason, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default);
        Task DeleteAsync(int id, int editedBy, string reason, CancellationToken ct = default);
    }
}
