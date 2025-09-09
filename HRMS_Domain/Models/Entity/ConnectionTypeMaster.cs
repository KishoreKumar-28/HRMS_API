using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ConnectionTypeMaster
{
    public int ConnectionTypeId { get; set; }

    public string ConnectionTypeCode { get; set; } = null!;

    public string ConnectionTypeName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsRealTime { get; set; }

    public bool RequiresInternet { get; set; }

    public bool IsSecure { get; set; }

    public int? DefaultPort { get; set; }

    public short DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AttendanceDevice> AttendanceDevices { get; set; } = new List<AttendanceDevice>();
}
