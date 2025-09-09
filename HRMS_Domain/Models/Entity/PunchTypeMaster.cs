using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PunchTypeMaster
{
    public int PunchTypeId { get; set; }

    public string PunchTypeCode { get; set; } = null!;

    public string PunchTypeName { get; set; } = null!;

    public bool IsEntry { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AttendancePunch> AttendancePunches { get; set; } = new List<AttendancePunch>();
}
