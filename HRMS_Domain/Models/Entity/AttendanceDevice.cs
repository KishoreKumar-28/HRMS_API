using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceDevice
{
    public int DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public int DeviceTypeId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AttendancePunch> AttendancePunches { get; set; } = new List<AttendancePunch>();

    public virtual DeviceTypeMaster DeviceType { get; set; } = null!;

    public virtual ICollection<DeviceUserMap> DeviceUserMaps { get; set; } = new List<DeviceUserMap>();
}
