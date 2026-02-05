using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class GoalKraoverallComment
{
    public long OverallCommentId { get; set; }

    public long? ParentCommentId { get; set; }

    public int UserId { get; set; }

    public string CommentText { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int QuarterlyReviewId { get; set; }

    public int? RevieweeId { get; set; }

    public int StatusId { get; set; }

    public virtual ICollection<GoalKraoverallComment> InverseParentComment { get; set; } = new List<GoalKraoverallComment>();

    public virtual GoalKraoverallComment? ParentComment { get; set; }

    public virtual QuarterlyReview QuarterlyReview { get; set; } = null!;

    public virtual User? Reviewee { get; set; }

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
