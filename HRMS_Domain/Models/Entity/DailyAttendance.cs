using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class DailyAttendance
{
    public long AttendanceId { get; set; }

    public int UserId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal? TotalHours { get; set; }

    public decimal? WorkingHours { get; set; }

    public decimal? BreakHours { get; set; }

    public int AttendanceStatusId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? FirstHalfStatusId { get; set; }

    public int? SecondHalfStatusId { get; set; }

    public string AttendanceStatusCode { get; set; } = null!;

    public bool IsAutoMarked { get; set; }

    public bool IsManuallyOverridden { get; set; }

    public bool IsFreezed { get; set; }

    public string? ManualOverrideRemarks { get; set; }

    public virtual ICollection<AttendanceRegularization> AttendanceRegularizations { get; set; } = new List<AttendanceRegularization>();

    public virtual AttendanceStatusMaster AttendanceStatus { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual AttendanceStatusMaster? FirstHalfStatus { get; set; }

    public virtual AttendanceStatusMaster? SecondHalfStatus { get; set; }

    public virtual User User { get; set; } = null!;
}
