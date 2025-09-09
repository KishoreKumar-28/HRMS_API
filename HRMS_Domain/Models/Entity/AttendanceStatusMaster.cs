using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceStatusMaster
{
    public int StatusId { get; set; }

    public string StatusCode { get; set; } = null!;

    public string StatusName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsCountedAsPresent { get; set; }

    public bool IsDeductible { get; set; }

    public string? DisplayColor { get; set; }

    public short DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<DailyAttendance2025> DailyAttendance2025s { get; set; } = new List<DailyAttendance2025>();

    public virtual ICollection<DailyAttendance2026> DailyAttendance2026s { get; set; } = new List<DailyAttendance2026>();

    public virtual ICollection<DailyAttendance2027> DailyAttendance2027s { get; set; } = new List<DailyAttendance2027>();

    public virtual ICollection<DailyAttendance2028> DailyAttendance2028s { get; set; } = new List<DailyAttendance2028>();
}
