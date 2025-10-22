using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class DeviceTypeMaster
{
    public int DeviceTypeId { get; set; }

    public string DeviceTypeCode { get; set; } = null!;

    public string DeviceTypeName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AttendanceDevice> AttendanceDevices { get; set; } = new List<AttendanceDevice>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<UserDevice> UserDevices { get; set; } = new List<UserDevice>();
}
