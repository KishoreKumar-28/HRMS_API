using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class GoalKrareview
{
    public long ReviewId { get; set; }

    public int Kraid { get; set; }

    public int ReviewerId { get; set; }

    public string EvaluationType { get; set; } = null!;

    public short RatingId { get; set; }

    public string? SummaryComment { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int StatusId { get; set; }

    public int QuarterlyReviewId { get; set; }

    public virtual ICollection<GoalKrareviewComment> GoalKrareviewComments { get; set; } = new List<GoalKrareviewComment>();

    public virtual GoalKra Kra { get; set; } = null!;

    public virtual QuarterlyReview QuarterlyReview { get; set; } = null!;

    public virtual RatingDefinition Rating { get; set; } = null!;

    public virtual User Reviewer { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;
}
