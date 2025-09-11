using System;
using System.Collections.Generic;
using System.Net;

namespace HRMS_Domain.Models.Entity;

public partial class AttendancePunch
{
    public long PunchId { get; set; }

    public int UserId { get; set; }

    public DateOnly PunchDate { get; set; }

    public DateTime PunchDateTime { get; set; }

    public int PunchTypeId { get; set; }

    public int PunchModeId { get; set; }

    public int? DeviceId { get; set; }

    public int? LocationId { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public IPAddress? Ipaddress { get; set; }

    public bool IsProcessed { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AttendanceException> AttendanceExceptions { get; set; } = new List<AttendanceException>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual AttendanceDevice? Device { get; set; }

    public virtual AttendanceLocation? Location { get; set; }

    public virtual PunchModeMaster PunchMode { get; set; } = null!;

    public virtual PunchTypeMaster PunchType { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
