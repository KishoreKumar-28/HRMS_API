using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VwCaptureAttendance
{
    public long? AttendanceId { get; set; }

    public int? UserId { get; set; }

    public string? EmployeeCode { get; set; }

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string? PersonalEmail { get; set; }

    public string? Gender { get; set; }

    public short? BranchId { get; set; }

    public string? BranchName { get; set; }

    public short? DepartmentId { get; set; }

    public string? DepartmentName { get; set; }

    public short? DesignationId { get; set; }

    public string? DesignationName { get; set; }

    public short? DivisionId { get; set; }

    public string? DivisionName { get; set; }

    public short? RoleId { get; set; }

    public string? RoleName { get; set; }

    public int? ReportingTo { get; set; }

    public string? ReportingManager { get; set; }

    public short? DefaultShiftId { get; set; }

    public string? DefaultShiftName { get; set; }

    public int? EmpTypeId { get; set; }

    public string? EmpTypeName { get; set; }

    public DateOnly? JoiningDate { get; set; }

    public Guid? CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public DateOnly? AttendanceDate { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal? WorkingHours { get; set; }

    public decimal? TotalHours { get; set; }

    public decimal? BreakHours { get; set; }

    public string? AttendanceStatus { get; set; }

    public string? RegularizationStatus { get; set; }

    public string? RegularizationReason { get; set; }

    public int? LeaveStatus { get; set; }

    public int? LeaveTypeId { get; set; }

    public string? LeaveTypeName { get; set; }

    public int? FromLeaveDayPart { get; set; }

    public int? ToLeaveDayPart { get; set; }

    public string? AssignedShiftName { get; set; }

    public string? AttendanceStatusCode { get; set; }

    public int? FirstHalfStatusId { get; set; }

    public string? FirstHalfStatusCode { get; set; }

    public int? SecondHalfStatusId { get; set; }

    public string? SecondHalfStatusCode { get; set; }
}
