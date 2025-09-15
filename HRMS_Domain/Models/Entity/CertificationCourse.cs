using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.Entity;

public partial class CertificationCourse
{
    public int CourseId { get; set; }

    public bool IsCertification { get; set; }

    public string CertificationCourseName { get; set; } = null!;

    public string? Institute { get; set; }

    public string InstituteName { get; set; } = null!;

    public string? ValidUpto { get; set; }

    public string YearOfPassing { get; set; } = null!;

    public string CourseAppraisal { get; set; } = null!;

    public bool Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public long? ReasonId { get; set; }

    public int UserId { get; set; }

    public bool? IsActive { get; set; }

    public int? StatusId { get; set; }

    [JsonIgnore]
    public virtual Status? StatusNavigation { get; set; }
    [JsonIgnore]
    public virtual User User { get; set; } = null!;
}
