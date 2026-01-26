using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class QuarterlyReview
{
    public int ReviewId { get; set; }

    public int Qid { get; set; }

    public string ReviewTitle { get; set; } = null!;

    public string YearRange { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AnnualReview> AnnualReviews { get; set; } = new List<AnnualReview>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<GoalKraoverallComment> GoalKraoverallComments { get; set; } = new List<GoalKraoverallComment>();

    public virtual ICollection<GoalKrareview> GoalKrareviews { get; set; } = new List<GoalKrareview>();

    public virtual QuarterMaster QidNavigation { get; set; } = null!;

    public virtual ICollection<QuarterlyReviewOutcome> QuarterlyReviewOutcomes { get; set; } = new List<QuarterlyReviewOutcome>();

    public virtual ICollection<QuarterlyReviewPotentialInput> QuarterlyReviewPotentialInputs { get; set; } = new List<QuarterlyReviewPotentialInput>();

    public virtual ICollection<WorkforceSignOffComment> WorkforceSignOffComments { get; set; } = new List<WorkforceSignOffComment>();
}
