using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PassportDatum
{
    public int PassportId { get; set; }

    public int UserId { get; set; }

    public bool? HasPassport { get; set; }

    public string? PassportNumber { get; set; }

    public string? Name { get; set; }

    public string? PlaceOfIssue { get; set; }

    public DateTime? IssuedOn { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? ValidityExpired { get; set; }

    public bool? Ecnrstatus { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
