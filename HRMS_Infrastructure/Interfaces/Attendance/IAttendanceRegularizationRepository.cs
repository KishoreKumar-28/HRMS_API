using HRMS_Domain.Constants;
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
        Task<AttendanceStatusMaster> GetStatusIdAsync(string statusCode, CancellationToken ct);
        Task<int?> GetReviewerForUserAsync(int userId, CancellationToken ct);
        Task MarkAttendanceAsPresentAsync(long attendanceId, int updatedBy, CancellationToken ct);
        Task<IReadOnlyList<PendingRegularizationDto>> GetPendingAttendancesForUserAsync(int userId, DateOnly from, DateOnly to, CancellationToken ct);
        Task<DailyAttendance> InsertDailyAsync(DailyAttendance entity, CancellationToken ct);
        Task<AttendanceRegularization?> GetWithUserAsync(long id, CancellationToken ct);
        Task<DailyAttendance?> GetDailyAsync(int userId, DateOnly date, CancellationToken ct);
        Task<DailyAttendance?> GetDailyAsync(long attendanceId, CancellationToken ct);
        Task<bool> ExistsAsync(int userId, DateOnly attendanceDate, CancellationToken ct);
        Task<AttendanceRegularization> GetWithUserAndAttendanceAsync(long regularizationId, CancellationToken ct);
        Task<string> GetUserNameByIdAsync(int userId, CancellationToken ct);
        Task<User> GetUserDetailsAsync(int userId, CancellationToken ct);
        Task<EmployeeAttendancePolicy?> GetPolicyByUserIdAsync(int userId, CancellationToken ct);
        Task<string> GetStatusCodeByIdAsync(int statusId, CancellationToken ct);
        Task<List<PendingRegularizationRowDto>> GetUsersPendingRegularizationForDateAsync(DateOnly date, CancellationToken ct);
        Task<string> GetUserEmailByIdAsync(int userId, CancellationToken ct);
        Task<AssignedShiftTimeOnly?> GetShiftForDateAsync(int userId, DateOnly date, CancellationToken ct);
        Task<string?> GetEmployeeCodeAsync(int userId, CancellationToken ct);
        Task<List<RawAttendanceBundle>> LoadAllAttendanceInputsForDateAsync(
        DateOnly date, CancellationToken ct);
        Task<List<LeaveTransaction>> GetLeavesForUserOnDateAsync(
    int userId, DateOnly date, CancellationToken ct);
        Task<List<DailyAttendance>> GetAttendancesForUserRangeAsync(
    int userId, DateOnly from, DateOnly to, CancellationToken ct);
        Task<List<RawAttendanceBundle>> LoadAttendanceInputsForRangeAsync(
    DateOnly from, DateOnly to, CancellationToken ct);
    }
}
