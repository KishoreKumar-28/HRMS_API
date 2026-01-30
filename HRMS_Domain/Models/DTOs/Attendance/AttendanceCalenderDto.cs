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
    public record AttendanceListRequestDto(
            int Page = 1,
            int PageSize = 25,
            int? UserId = null,
            int? DepartmentId = null,
            int? DivisionId = null,
            int? DesignationId = null,
            List<int>? EmployeeIds = null,
            string? EmployeeCode = null,
            string? SearchText = null,
            DateOnly? FromDate = null,
            DateOnly? ToDate = null,
            string? AttendanceStatus = null,
            string? RegularizationStatus = null,
            int? LeaveStatus = null // 🔹 Integer value (0-4) for filtering by leave approval
        );
    public sealed record AttendanceListItemDto(
           long AttendanceId,
           DateOnly? AttendanceDate,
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
    public record AttendanceSummaryDto(
            int UserId,
            string EmployeeCode,
            string EmployeeName,
            string? DepartmentName,
            string? DivisionName,
            string? DesignationName,
            string? ReportingManagerName,
            decimal TotalDays,
            decimal BusinessDays,
            decimal PresentDays,
            decimal AbsentDays,
            decimal LeaveDays,
            decimal HolidayDays,
            decimal WeekOffDays,
            decimal SickLeaveDays,
            decimal CasualLeaveDays,
            decimal CompOffLeaveDays,
            decimal LossOfPayDays,
            decimal TotalLeaveBalance
        );
    public record AttendanceSummaryRequestDto(
            int Page = 1,
            int PageSize = 25,
            int? DepartmentId = null,
            int? DivisionId = null,
            int? DesignationId = null,
            List<int>? EmployeeIds = null,
            string? EmployeeCode = null,
            string? SearchText = null,
            DateOnly? FromDate = null,
            DateOnly? ToDate = null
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
    public class LateEarlyReportRawDto
    {
        public int UserId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime AttendanceDate { get; set; }
        public DateTimeOffset? CheckInTime { get; set; }
        public DateTimeOffset? CheckOutTime { get; set; }
        public decimal TotalHours { get; set; }
        public decimal WorkingHours { get; set; }
        public string AttendanceStatus { get; set; } = string.Empty;
        public bool IsLate { get; set; }
        public bool IsEarly { get; set; }
        public string? LateBy { get; set; }
        public string? LeftEarlyBy { get; set; }
        public string? RegularizationStatus { get; set; }
        public string? RegularizationReason { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string DesignationName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string Shift {  get; set; } = string.Empty;
    }
    public record LateEarlyReportDto(
        int UserId,
        string EmployeeCode,
        string EmployeeName,
        DateOnly AttendanceDate,
        DateTimeOffset? CheckInTime,
        DateTimeOffset? CheckOutTime,
        decimal TotalHours,
        decimal WorkingHours,
        string AttendanceStatus,
        bool IsLate,
        bool IsEarly,
        string? LateBy,
        string? LeftEarlyBy,
        string? RegularizationStatus,
        string? RegularizationReason,
        string DepartmentName,
        string DesignationName,
        string DivisionName,
        string Shift
    );
    public class EmployeeAttendanceGroupDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string DesignationName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string EmpTypeName { get; set; } = string.Empty;
        public string ReportingManager { get; set; } = string.Empty;

        public DateOnly? DateOfBirth { get; set; }
        public DateOnly? DateOfJoining { get; set; }
        public DateOnly? DateOfRelieving { get; set; }

        // 🟩 Summary columns
        public double Present { get; set; }
        public double Leave { get; set; }
        public double Absent { get; set; }
        public double LOP { get; set; }
        public double Holiday { get; set; }
        public double Offs { get; set; }
        public double OdOtOs { get; set; }

        public List<EmployeeAttendanceItemDto> Attendance { get; set; } = new();
    }
    public class EmployeeAttendanceItemDto
    {
        public DateOnly AttendanceDate { get; set; }
        public string Day => AttendanceDate.ToString("dddd"); 

        public string ShiftName { get; set; } = string.Empty;
        public string AttendanceStatus { get; set; } = string.Empty;
        public string FirstHalfAttendanceStatus { get; set; } = string.Empty;
        public string SecondHalfAttendanceStatus { get; set; } = string.Empty;
        public string AttendanceStatusCode { get; set; } = string.Empty;

        public string RegularizationStatus { get; set; } = string.Empty;
        public string LeaveStatus { get; set; } = string.Empty;

        // Web (database) checkin/out — existing semantics preserved
        public DateTime? WebCheckInTime { get; set; }
        public DateTime? WebCheckOutTime { get; set; }


        // Biometric device checkin/out (calculated using first-in & last-out in provided window)
        public DateTime? BioCheckInTime { get; set; }
        public DateTime? BioCheckOutTime { get; set; }

        public decimal WorkingHours { get; set; }
        public decimal BreakHours { get; set; }
        public decimal ExtraHours { get; set; }
    }
}
