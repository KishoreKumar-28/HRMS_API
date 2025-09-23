using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceStatusRepository
    {
        Task<IReadOnlyList<AttendanceStatusMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<AttendanceStatusMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<AttendanceStatusMaster> CreateAsync(AttendanceStatusMaster entity, CancellationToken ct = default);
        Task<AttendanceStatusMaster> UpdateAsync(AttendanceStatusMaster entity, CancellationToken ct = default);
        Task DeleteAsync(AttendanceStatusMaster entity, CancellationToken ct = default);
    }
}
