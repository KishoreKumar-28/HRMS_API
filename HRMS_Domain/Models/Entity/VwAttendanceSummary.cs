using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VwAttendanceSummary
{
    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public string? EmployeeCode { get; set; }

    public Guid? CompanyId { get; set; }

    public short? BranchId { get; set; }

    public string? DepartmentName { get; set; }

    public string? DivisionName { get; set; }

    public long? TotalDays { get; set; }

    public long? PresentDays { get; set; }

    public long? HolidayDays { get; set; }

    public long? WeekOffDays { get; set; }

    public long? LeaveDays { get; set; }

    public long? AbsentDays { get; set; }
}
