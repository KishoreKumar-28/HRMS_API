using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceStatusRepository
    {
        Task<(IReadOnlyList<AttendanceStatusMaster> Items, int TotalCount)> ListAsync(
            bool? isActive, bool? isHalfDayApplicable, string? q, int page, int pageSize, CancellationToken ct = default);
        Task<AttendanceStatusMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default);
        Task<AttendanceStatusMaster> CreateAsync(AttendanceStatusMaster entity, string reasonText, int createdBy, CancellationToken ct = default);
        Task<AttendanceStatusMaster> UpdateAsync(AttendanceStatusMaster entity, object oldSnapshot, string reasonText, int editedBy, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, string reasonText, int editedBy, CancellationToken ct = default);
    }
}
