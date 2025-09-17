using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class DrivingDatum
{
    public int Dlid { get; set; }

    public int UserId { get; set; }

    public bool? HasLicense { get; set; }

    public bool? TwoWheeler { get; set; }

    public bool? FourWheeler { get; set; }

    public bool? National { get; set; }

    public bool? International { get; set; }

    public string? LicenseNo { get; set; }

    public bool? IsActive { get; set; }

    public string? PlaceOfIssue { get; set; }

    public string? ValidMonth { get; set; }

    public string? ValidYear { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
