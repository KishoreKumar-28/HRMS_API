using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PersonalDatum
{
    public int PersonalId { get; set; }

    public int UserId { get; set; }

    public string? Name { get; set; }

    public string? ShortName { get; set; }

    public DateTime? Dob { get; set; }

    public string? OfficialEmail { get; set; }

    public string? PersonalEmail { get; set; }

    public string? CountryOfBirth { get; set; }

    public string? DomicileState { get; set; }

    public string? PlaceOfBirth { get; set; }

    public string? HighQualification { get; set; }

    public bool? IsSpeciallyAbled { get; set; }

    public string? Religion { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public bool? IsActive { get; set; }

    public string? ContactNumber { get; set; }

    public string? AlternateContactNumber { get; set; }

    public string? EmergencyContactName { get; set; }

    public string? EmergencyContactNumber { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
