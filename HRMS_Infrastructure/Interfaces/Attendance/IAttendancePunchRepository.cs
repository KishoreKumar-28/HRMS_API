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
    public interface IAttendancePunchRepository
    {
        Task<int> GetPunchTypeIdByCodeAsync(string code, CancellationToken ct = default);
        Task<int> GetPunchModeIdByCodeAsync(string code, CancellationToken ct = default);
        Task<int> GetStatusIdByCodeAsync(string statusCode, CancellationToken ct = default);
        Task<int> GetStatusIdByShortCodeAsync(string statusCode, CancellationToken ct = default);
        Task<AttendanceStatusMaster> GetStatusAsync(int statusId, CancellationToken ct);
        Task<AssignedShiftDto?> GetAssignedShiftAsync(int userId, DateOnly date, CancellationToken ct = default);
        Task<AttendancePunch> InsertPunchAsync(AttendancePunch entity, CancellationToken ct = default);
        Task<List<AttendancePunch>> ListDayPunchesAsync(int userId, DateOnly attendanceDate, bool? crossMidnight = null, TimeOnly? shiftStart = null, TimeOnly? shiftEnd = null, CancellationToken ct = default);
        Task<DailyAttendance?> GetDailyAsync(int userId, DateOnly attendanceDate, CancellationToken ct = default);
        Task UpsertDailyAsync(DailyAttendance daily, CancellationToken ct = default);
        Task<AttendanceLocation?> GetLocationAsync(int locationId, CancellationToken ct = default);
        Task<bool> IsHolidayAsync(int userId, DateOnly date, CancellationToken ct);
        Task<bool> IsWeeklyOffAsync(int userId, DateOnly date, CancellationToken ct);
        Task<decimal?> GetRequiredHoursFromPolicyAsync(int userId, CancellationToken ct);
        Task<Shift?> GetShiftForDateAsync(int userId, DateOnly date, CancellationToken ct);
        Task<string?> GetHalfDayLeaveTypeAsync(int userId, DateOnly date, CancellationToken ct);
        Task<PolicyConfigDto?> GetPolicyConfigForUserOnDateAsync(int userId, DateOnly date, CancellationToken ct);
        Task<decimal?> GetRequiredHoursFromPolicyOnDateAsync(int userId, DateOnly date, CancellationToken ct);
        Task<bool> HasApprovedWfhAsync(int userId, DateOnly date, CancellationToken ct = default);
        /*        Task<List<AttendancePunch>> ListAllPunchesForUserAsync(int userId, CancellationToken ct);
        */
        Task<List<AttendancePunch>> ListPunchesBetweenAsync(
      int userId,
      DateTime windowStartLocal,
      DateTime windowEndLocal,
      CancellationToken ct = default);
        Task<List<int>> GetUsersByShiftTypeAsync(bool crossMidnight, DateOnly date, CancellationToken ct);
        Task<(string? fh, string? sh)> GetLeaveShortCodesForDateAsync(
   int userId,
   DateOnly date,
   CancellationToken ct);
        Task<List<LeaveTransaction>> GetLeavesForUserOnDateAsync(
    int userId,
    DateOnly date,
    CancellationToken ct);
        Task<string> GetStatusShortCodeByIdAsync(int statusId, CancellationToken ct);
        Task<AttendanceRegularization?> GetApprovedRegularizationAsync(
    int userId,
    DateOnly date,
    CancellationToken ct);

        /// <summary>
        /// Validates whether attendance is frozen for a user on a given date.
        /// Throws exception if frozen.
        /// </summary>
        Task EnsureAttendanceNotFrozenAsync(
            int userId,
            DateOnly date,
            CancellationToken ct);

		/// <summary>
		/// Validates whether attendance is frozen for a user for any date in the given range (inclusive).
		/// Throws exception if any date is frozen.
		/// </summary>
		Task EnsureAttendanceNotFrozenAsync(
			int userId,
			DateOnly fromDate,
			DateOnly toDate,
			CancellationToken ct);
        Task<IReadOnlyList<DailyAttendance>> ListFreezeAsync(
    int? userId,
    bool? isFreezed,
    DateOnly? fromDate,
    DateOnly? toDate,
    CancellationToken ct);

    }
}
