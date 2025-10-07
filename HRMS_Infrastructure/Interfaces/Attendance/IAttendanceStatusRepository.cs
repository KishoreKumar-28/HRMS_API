using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceStatusRepository
    {
        /// <summary>Lists statuses optionally filtered by Active flag or search text.</summary>
        Task<IReadOnlyList<AttendanceStatusMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);

        /// <summary>Gets a specific status record by Id.</summary>
        Task<AttendanceStatusMaster?> GetAsync(int id, CancellationToken ct = default);

        /// <summary>Checks if any active record exists with same Code or Name.</summary>
        Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default);

        /// <summary>Creates a new status inside a transaction and logs audit.</summary>
        Task<AttendanceStatusMaster> CreateAsync(AttendanceStatusMaster entity, string reason, int userId, CancellationToken ct = default);

        /// <summary>Updates an existing status inside a transaction and logs audit.</summary>
        Task<AttendanceStatusMaster> UpdateAsync(AttendanceStatusMaster oldEntity, AttendanceStatusMaster updatedEntity, string reason, int userId, CancellationToken ct = default);

        /// <summary>Activates or deactivates a status inside a transaction and logs audit.</summary>
        Task ActivateAsync(AttendanceStatusMaster oldEntity, AttendanceStatusMaster updatedEntity, string reason, int userId, CancellationToken ct = default);

        /// <summary>Deletes (deactivates) a status inside a transaction and logs audit.</summary>
        Task DeleteAsync(AttendanceStatusMaster oldEntity, AttendanceStatusMaster updatedEntity, string reason, int userId, CancellationToken ct = default);
    }
}
