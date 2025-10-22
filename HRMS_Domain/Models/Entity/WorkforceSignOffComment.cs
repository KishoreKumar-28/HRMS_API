using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class WorkforceSignOffComment
{
    public long SignOffId { get; set; }

    public int GoalId { get; set; }

    public long? ParentSignOffId { get; set; }

    public int UserId { get; set; }

    public string CommentText { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual QuarterlyGoal Goal { get; set; } = null!;

    public virtual ICollection<WorkforceSignOffComment> InverseParentSignOff { get; set; } = new List<WorkforceSignOffComment>();

    public virtual WorkforceSignOffComment? ParentSignOff { get; set; }

    public virtual User User { get; set; } = null!;
}
