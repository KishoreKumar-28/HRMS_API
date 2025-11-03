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
        int? DepartmentId,
        int? DivisionId,
        DateOnly? FromDate,
        DateOnly? ToDate,
        string? EmployeeCode = null,
        string? SearchText = null);
    public sealed record AttendanceListItemDto(
           long AttendanceId,
           DateOnly AttendanceDate,
           string Day,
           string EmployeeName,
           string EmployeeCode,
           string ShiftName,
           string Department,
           string Division,
           DateTime? CheckInTime,
           DateTime? CheckOutTime,
           decimal? WorkingHours,
           decimal? ExtraHours,
           string AttendanceStatus,
           string RegularizationStatus,
           string LeaveStatus
       );
    public sealed record AttendanceSummaryDto(
          int UserId,
          string EmployeeName,
          string EmployeeCode,
          string Department,
          string Division,
          decimal TotalDays,
          decimal BusinessDays,
          decimal PresentDays,
          decimal AbsentDays,
          decimal LeaveDays,
          decimal HolidayDays,
          decimal WeekOffDays

      );
    public sealed record AttendanceSummaryRequestDto(
       int? UserId,
       int? Year,
       int? Month,
       int? DepartmentId,
       int? DivisionId,
       DateOnly? FromDate,
       DateOnly? ToDate,
       string? EmployeeCode,
       string? SearchText,
       int Page = 1,
       int PageSize = 25
   );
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
    public sealed record CalendarRosterDto(
        DateOnly Date,
        string Day,
        string Shift,
        TimeOnly? CheckIn,
        TimeOnly? CheckOut,
        string Status);
    public sealed record LateEarlyReportDto(
        int UserId,
        string EmployeeCode,
        string EmployeeName,
        DateOnly AttendanceDate,
        TimeOnly? CheckInTime,
        TimeOnly? CheckOutTime,
        decimal WorkingHours,
        string AttendanceStatus,
        bool IsLate,
        bool IsEarly,
        string? LateBy,
        string? LeftEarlyBy
    );
}
