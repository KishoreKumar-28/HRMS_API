using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class DeviceTypeMaster
{
    public int DeviceTypeId { get; set; }

    public string DeviceTypeCode { get; set; } = null!;

    public string DeviceTypeName { get; set; } = null!;

    public string? Description { get; set; }

    public List<string>? SupportedPunchModes { get; set; }

    public bool RequiresInstallation { get; set; }

    public bool IsPortable { get; set; }

    public short DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AttendanceDevice> AttendanceDevices { get; set; } = new List<AttendanceDevice>();

}
