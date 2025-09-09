using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VDailyAttendanceDashboard
{
    public DateOnly? AttendanceDate { get; set; }

    public long? TotalEmployees { get; set; }

    public long? Present { get; set; }

    public long? Absent { get; set; }

    public long? Late { get; set; }

    public long? HalfDay { get; set; }

    public long? OnLeave { get; set; }

    public long? WorkFromHome { get; set; }

    public decimal? AvgWorkingHours { get; set; }

    public decimal? AttendancePercentage { get; set; }
}
