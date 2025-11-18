using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CandidateOfferStatus
{
    public int Id { get; set; }

    public int CandidateId { get; set; }

    public bool? IsOfferReleased { get; set; }

    public bool? IsOfferAccepted { get; set; }

    public string? OfferLetterUrl { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual CandidateScreening Candidate { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;
}
