using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class IdentificationDetail
{
    public int IdentificationId { get; set; }

    public int UserId { get; set; }

    public string PanNo { get; set; } = null!;

    public string NameAsPerPanNo { get; set; } = null!;

    public string? PanFileName { get; set; }

    public string AadharNo { get; set; } = null!;

    public string NameAsPerAadhar { get; set; } = null!;

    public string? AadharFileName { get; set; }

    public string? Pfno { get; set; }

    public string? Esino { get; set; }

    public string? ElectionCardNo { get; set; }

    public string? RationCardNo { get; set; }

    public string? NationalPopulationRegister { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public string? PanFileUrl { get; set; }

    public string? AadharFileUrl { get; set; }

    public bool? IsAdharVerified { get; set; }

    public string? Uan { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
