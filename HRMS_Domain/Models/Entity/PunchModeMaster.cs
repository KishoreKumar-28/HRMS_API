using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PunchModeMaster
{
    public int PunchModeId { get; set; }

    public string PunchModeCode { get; set; } = null!;

    public string PunchModeName { get; set; } = null!;

    public string? Description { get; set; }

    public bool RequiresLocation { get; set; }

    public bool RequiresPhoto { get; set; }

    public bool RequiresBiometric { get; set; }

    public bool IsSecure { get; set; }

    public short DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AttendancePunches2025> AttendancePunches2025s { get; set; } = new List<AttendancePunches2025>();

    public virtual ICollection<AttendancePunches2026> AttendancePunches2026s { get; set; } = new List<AttendancePunches2026>();

    public virtual ICollection<AttendancePunches2027> AttendancePunches2027s { get; set; } = new List<AttendancePunches2027>();

    public virtual ICollection<AttendancePunches2028> AttendancePunches2028s { get; set; } = new List<AttendancePunches2028>();
}
