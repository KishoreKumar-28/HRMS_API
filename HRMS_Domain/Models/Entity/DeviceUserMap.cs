using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class DeviceUserMap
{
    public int DeviceUserMapId { get; set; }

    public int DeviceId { get; set; }

    public string DeviceUserCode { get; set; } = null!;

    public int UserId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual AttendanceDevice Device { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
