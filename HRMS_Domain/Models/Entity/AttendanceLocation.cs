using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceLocation
{
    public int LocationId { get; set; }

    public string LocationName { get; set; } = null!;

    public short CompanyId { get; set; }

    public short? BranchId { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public int RadiusMeters { get; set; }

    public string? Address { get; set; }

    public short? CityId { get; set; }

    public short? StateId { get; set; }

    public short? CountryId { get; set; }

    public string? PinCode { get; set; }

    public List<string>? AllowedIpranges { get; set; }

    public bool IsGeoFencingEnabled { get; set; }

    public bool IsIprestrictionEnabled { get; set; }

    public bool RequirePhotoCapture { get; set; }

    public List<string>? LocationImageUrls { get; set; }

    public string? FloorPlanUrl { get; set; }

    public List<string>? AttachedDocumentUrls { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AttendanceDevice> AttendanceDevices { get; set; } = new List<AttendanceDevice>();

    public virtual Branch? Branch { get; set; }

    public virtual City? City { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Country? Country { get; set; }

    public virtual State? State { get; set; }
}
