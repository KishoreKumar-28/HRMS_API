using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendanceRegularizationRepository
    {
        Task<IQueryable<AttendanceRegularization>> QueryAsync(CancellationToken ct);
        Task<AttendanceRegularization?> GetAsync(long id, CancellationToken ct);
        Task<IReadOnlyList<AttendanceRegularization>> GetManyAsync(IReadOnlyList<long> ids, CancellationToken ct);
        Task<AttendanceRegularization> CreateAsync(AttendanceRegularization entity, CancellationToken ct);
        Task<AttendanceRegularization> UpdateAsync(AttendanceRegularization entity, CancellationToken ct);
        Task UpdateManyAsync(IEnumerable<AttendanceRegularization> entities, CancellationToken ct);
        Task<int> GetStatusIdAsync(string statusCode, CancellationToken ct);
        Task<int?> GetReviewerForUserAsync(int userId, CancellationToken ct);
        Task MarkAttendanceAsPresentAsync(long attendanceId, int updatedBy, CancellationToken ct);
        Task<IReadOnlyList<PendingRegularizationDto>> GetPendingAttendancesForUserAsync(int userId, CancellationToken ct);
    }
}
