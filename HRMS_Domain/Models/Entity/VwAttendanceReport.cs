using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VwAttendanceReport
{
    public long? AttendanceId { get; set; }

    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public string? EmployeeCode { get; set; }

    public Guid? CompanyId { get; set; }

    public short? BranchId { get; set; }

    public string? DepartmentName { get; set; }

    public string? DivisionName { get; set; }

    public DateOnly? AttendanceDate { get; set; }

    public string? ShiftName { get; set; }

    public string? ShiftCode { get; set; }

    public decimal? StartTime { get; set; }

    public decimal? EndTime { get; set; }

    public short? GraceInMinutes { get; set; }

    public short? GraceOutMinutes { get; set; }

    public string? AttendanceStatus { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal? WorkingHours { get; set; }

    public decimal? TotalHours { get; set; }

    public bool? IsLate { get; set; }

    public bool? IsEarly { get; set; }

    public int? LeaveStatusCode { get; set; }

    public string? HolidayName { get; set; }

    public string? FinalStatus { get; set; }
}
