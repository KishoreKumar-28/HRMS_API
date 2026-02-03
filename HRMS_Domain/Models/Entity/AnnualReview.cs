using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualReview
{
    public int AnnualReviewId { get; set; }

    public Guid CompanyId { get; set; }

    public int EmployeeId { get; set; }

    public string FinancialYear { get; set; } = null!;

    public int StatusId { get; set; }

    public string? EmployeeOverallComment { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? QuarterlyReviewId { get; set; }

    public int? ManagerId { get; set; }

    public string? ManagerOverallComment { get; set; }

    public string? HrOverallComment { get; set; }

    public DateTime? HrActionAt { get; set; }

    public int? HrActionBy { get; set; }

    public virtual ICollection<AnnualAttributeResponse> AnnualAttributeResponses { get; set; } = new List<AnnualAttributeResponse>();

    public virtual ICollection<AnnualReflectionAnswer> AnnualReflectionAnswers { get; set; } = new List<AnnualReflectionAnswer>();

    public virtual ICollection<AnnualReviewNineBoxOutcome> AnnualReviewNineBoxOutcomes { get; set; } = new List<AnnualReviewNineBoxOutcome>();

    public virtual ICollection<AnnualTrainingNeed> AnnualTrainingNeeds { get; set; } = new List<AnnualTrainingNeed>();

    public virtual Company Company { get; set; } = null!;

    public virtual User Employee { get; set; } = null!;

    public virtual User? Manager { get; set; }

    public virtual QuarterlyReview? QuarterlyReview { get; set; }

    public virtual Status Status { get; set; } = null!;
}
