using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceLocation
{
    public int LocationId { get; set; }

    public string LocationName { get; set; } = null!;

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public int RadiusMeters { get; set; }

    public bool IsGeoFencingEnabled { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AttendancePunch> AttendancePunches { get; set; } = new List<AttendancePunch>();
}
