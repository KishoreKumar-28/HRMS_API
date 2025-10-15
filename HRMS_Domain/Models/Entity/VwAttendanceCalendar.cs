using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class VwAttendanceCalendar
{
    public int? UserId { get; set; }

    public DateOnly? AttendanceDate { get; set; }

    public string? ShiftName { get; set; }

    public string? FinalStatus { get; set; }
}
