using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualReview
{
    public int AnnualReviewId { get; set; }

    public Guid CompanyId { get; set; }

    public int EmployeeId { get; set; }

    public string FinancialYear { get; set; } = null!;

    public int? QuarterlyReviewId { get; set; }

    public int StatusId { get; set; }

    public string? OverallComments { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AnnualAttributeResponse> AnnualAttributeResponses { get; set; } = new List<AnnualAttributeResponse>();

    public virtual ICollection<AnnualReflectionAnswer> AnnualReflectionAnswers { get; set; } = new List<AnnualReflectionAnswer>();

    public virtual ICollection<AnnualTrainingNeed> AnnualTrainingNeeds { get; set; } = new List<AnnualTrainingNeed>();

    public virtual Company Company { get; set; } = null!;

    public virtual User Employee { get; set; } = null!;

    public virtual QuarterlyReview? QuarterlyReview { get; set; }

    public virtual Status Status { get; set; } = null!;
}
