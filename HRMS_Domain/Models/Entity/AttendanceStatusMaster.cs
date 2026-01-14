using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceStatusMaster
{
    public int StatusId { get; set; }

    public string StatusCode { get; set; } = null!;

    public string StatusName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public string ShortCode { get; set; } = null!;

    public bool IsPresent { get; set; }

    public bool IsAbsent { get; set; }

    public bool IsLeave { get; set; }

    public bool IsWeekOff { get; set; }

    public bool IsHoliday { get; set; }

    public bool IsWfh { get; set; }

    public bool IsLossOfPay { get; set; }

    public bool CountsAsPaid { get; set; }

    public bool IsHalfDayApplicable { get; set; }

    public virtual ICollection<AttendanceRegularization> AttendanceRegularizations { get; set; } = new List<AttendanceRegularization>();

    public virtual ICollection<CompOffMaster> CompOffMasters { get; set; } = new List<CompOffMaster>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<DailyAttendance> DailyAttendanceAttendanceStatuses { get; set; } = new List<DailyAttendance>();

    public virtual ICollection<DailyAttendance> DailyAttendanceFirstHalfStatuses { get; set; } = new List<DailyAttendance>();

    public virtual ICollection<DailyAttendance> DailyAttendanceSecondHalfStatuses { get; set; } = new List<DailyAttendance>();

    public virtual User? EditedByNavigation { get; set; }
}
