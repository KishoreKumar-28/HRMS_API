using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VCurrentMonthAttendance
{
    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public string? EmployeeCode { get; set; }

    public string? DepartmentName { get; set; }

    public string? DesignationName { get; set; }

    public long? TotalDays { get; set; }

    public long? PresentDays { get; set; }

    public long? AbsentDays { get; set; }

    public long? HalfDays { get; set; }

    public long? LateDays { get; set; }

    public decimal? TotalWorkedHours { get; set; }

    public decimal? TotalOvertimeHours { get; set; }

    public decimal? AvgLateMinutes { get; set; }

    public decimal? AttendancePercentage { get; set; }
}
