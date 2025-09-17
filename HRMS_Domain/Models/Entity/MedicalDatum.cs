using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MedicalDatum
{
    public int MedicalId { get; set; }

    public int UserId { get; set; }

    public string? BloodGroup { get; set; }

    public string? EyePowerRight { get; set; }

    public string? EyePowerLeft { get; set; }

    public decimal? Height { get; set; }

    public decimal? Weight { get; set; }

    public string? Hospitalization { get; set; }

    public bool? IsActive { get; set; }

    public string? History { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
