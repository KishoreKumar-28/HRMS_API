using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PunchModeMaster
{
    public int PunchModeId { get; set; }

    public string PunchModeCode { get; set; } = null!;

    public string PunchModeName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AttendancePunch> AttendancePunches { get; set; } = new List<AttendancePunch>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }
}
