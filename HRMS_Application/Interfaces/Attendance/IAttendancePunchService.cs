using HRMS_Domain.Models.DTOs.Attendance;

namespace HRMS_Application.Interfaces.Attendance
{
    /// <summary>
    /// Provides punch-related attendance operations including 
    /// check-in, check-out, break management, timeline retrieval
    /// and scheduler-driven attendance recalculation.
    /// </summary>
    public interface IAttendancePunchService
    {
        /// <summary>
        /// Records a Check-In punch for the specified user.
        /// </summary>
        /// <param name="currentUserId">The ID of the user performing the punch.</param>
        /// <param name="dto">Punch request containing geo-location, timestamp, etc.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Returns punch result along with summary placeholder data.</returns>
        Task<PunchResultDto> CheckInAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default);

        /// <summary>
        /// Records a Break-Out punch for the user.
        /// </summary>
        Task<PunchResultDto> BreakOutAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default);

        /// <summary>
        /// Records a Break-In punch for the user.
        /// </summary>
        Task<PunchResultDto> BreakInAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default);

        /// <summary>
        /// Records a Check-Out punch for the user.
        /// </summary>
        Task<PunchResultDto> CheckOutAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default);

        /// <summary>
        /// Returns the merged biometric + web punches for a user for the selected date,
        /// adjusted for day-shift or cross-midnight scenarios.
        /// </summary>
        /// <param name="currentUserId">The user identifier.</param>
        /// <param name="attendanceDate">Date for which punches are requested.</param>
        /// <returns>Ordered timeline of punches.</returns>
        Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(int currentUserId, DateOnly attendanceDate, CancellationToken ct = default);

        /// <summary>
        /// Recalculates attendance for a user for the given date range.
        /// Merges web + biometric logs and computes attendance status.
        /// </summary>
        Task<bool> RecalculateAttendanceAsync(int userId, DateOnly fromDate, DateOnly toDate, CancellationToken ct);

        /// <summary>
        /// Recalculates attendance for only the dates where shift assignment updates were made.
        /// </summary>
        Task<bool> RecalculateAttendanceForShiftAssignmentAsync(int userId, List<DateOnly> dates, CancellationToken ct);

        /// <summary>
        /// Scheduler-driven recalculation for all DAY-SHIFT users for a given date.
        /// </summary>
        Task RecalculateAttendanceForDayShiftAsync(DateOnly date, CancellationToken ct);

        /// <summary>
        /// Scheduler-driven recalculation for all NIGHT-SHIFT users for a given date.
        /// </summary>
        Task RecalculateAttendanceForNightShiftAsync(DateOnly date, CancellationToken ct);
        Task<LiveWorkSummaryDto> GetMyLiveWorkSummaryAsync(int uid, DateOnly d, CancellationToken ct);
        Task ManualUpdateAttendanceAsync(
               ManualAttendanceUpdateDto dto,
               CancellationToken ct);
        Task FreezeAttendanceRangeAsync(
              AttendanceFreezeRequestDto dto,
              CancellationToken ct);
        Task UnfreezeAttendanceRangeAsync(
    AttendanceUnfreezeRequestDto dto,
    CancellationToken ct);

        Task<IReadOnlyList<AttendanceFreezeOutDto>> ListAttendanceFreezeAsync(
            int? userId,
            bool? isFreezed,
            DateOnly? fromDate,
            DateOnly? toDate,
            CancellationToken ct);

    }
}
