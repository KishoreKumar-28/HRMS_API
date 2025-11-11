using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MvCaptureAttendance
{
    public long? AttendanceId { get; set; }

    public int? UserId { get; set; }

    public string? EmployeeCode { get; set; }

    public string? UserName { get; set; }

    public short? DepartmentId { get; set; }

    public string? DepartmentName { get; set; }

    public short? DesignationId { get; set; }

    public string? DesignationName { get; set; }

    public short? DivisionId { get; set; }

    public string? DivisionName { get; set; }

    public DateOnly? AttendanceDate { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal? WorkingHours { get; set; }

    public decimal? TotalHours { get; set; }

    public string? AttendanceStatus { get; set; }

    public string? RegularizationStatus { get; set; }

    public string? RegularizationReason { get; set; }

    public int? LeaveStatus { get; set; }

    public int? LeaveTypeId { get; set; }

    public string? LeaveTypeName { get; set; }

    public string? ShiftName { get; set; }
}
