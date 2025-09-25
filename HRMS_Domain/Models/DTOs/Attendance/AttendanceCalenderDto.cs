using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record AttendanceCalendarDto(
           int UserId,
           int Month,
           int Year,
           IReadOnlyList<AttendanceDayDto> Days);

    public sealed record AttendanceDayDto(
        DateOnly Date,
        string Day,
        string Shift,
        string Status);
    public sealed record AttendanceListRequestDto(
        int Page,
        int PageSize,
        int? UserId,
        DateOnly? FromDate,
        DateOnly? ToDate);

    public sealed record AttendanceListItemDto(
        long AttendanceId,
        DateOnly AttendanceDate,
        string Day,
        string EmployeeName,
        string EmpCode,
        string ShiftName,
        DateTime? Login,
        DateTime? Logout,
        decimal? WorkingHours,
        decimal? ExtraHours,
        string Status,
        string RegularizationStatus,
        string LeaveStatus);

    public sealed record AttendanceSummaryDto(
        int TotalDays,
        int PresentDays,
        int AbsentDays,
        int LeaveDays,
        int HalfDays,
        int Holidays,
        int WeekOffs);

    public sealed record WorkScheduleDto(
        DateOnly WeekStart,
        DateOnly WeekEnd,
        IReadOnlyList<WorkScheduleDayDto> Days);

    public sealed record WorkScheduleDayDto(
        DateOnly Date,
        string Day,
        string ShiftName,
        string ShiftTime,
        string Status,
        string? LeaveType,
        decimal? WorkingHours);

}
