using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class GoalKrareviewComment
{
    public long CommentId { get; set; }

    public long ReviewId { get; set; }

    public long? ParentCommentId { get; set; }

    public int UserId { get; set; }

    public string CommentText { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<GoalKrareviewComment> InverseParentComment { get; set; } = new List<GoalKrareviewComment>();

    public virtual GoalKrareviewComment? ParentComment { get; set; }

    public virtual GoalKrareview Review { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
