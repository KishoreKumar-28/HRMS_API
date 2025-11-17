using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CandidateExperience
{
    public int ExperienceId { get; set; }

    public string? Experience { get; set; }

    public string? JobTitle { get; set; }

    public string? CompanyName { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Address { get; set; }

    public string? ContactInfo { get; set; }

    public int CandidateId { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual CandidateScreening Candidate { get; set; } = null!;

    public virtual ICollection<CandidateScreening> CandidateScreenings { get; set; } = new List<CandidateScreening>();
}
