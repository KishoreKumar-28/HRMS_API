using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceLocationRepository
    {
        Task<IReadOnlyList<AttendanceLocation>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<AttendanceLocation?> GetAsync(int id, CancellationToken ct = default);
        Task<AttendanceLocation> CreateAsync(AttendanceLocation entity, CancellationToken ct = default);
        Task<AttendanceLocation> UpdateAsync(AttendanceLocation entity, CancellationToken ct = default);
        Task DeleteAsync(AttendanceLocation entity, CancellationToken ct = default);
    }
}
