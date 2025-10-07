using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceLocationRepository
    {
        Task<IReadOnlyList<AttendanceLocation>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<AttendanceLocation?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default);
        Task<AttendanceLocation> CreateAsync(AttendanceLocation entity, string reason, int userId, CancellationToken ct = default);
        Task<AttendanceLocation> UpdateAsync(AttendanceLocation oldEntity, AttendanceLocation newEntity, string reason, int userId, CancellationToken ct = default);
        Task ActivateAsync(AttendanceLocation oldEntity, AttendanceLocation newEntity, string reason, int userId, CancellationToken ct = default);
        Task DeleteAsync(AttendanceLocation oldEntity, AttendanceLocation newEntity, string reason, int userId, CancellationToken ct = default);
    }
}
