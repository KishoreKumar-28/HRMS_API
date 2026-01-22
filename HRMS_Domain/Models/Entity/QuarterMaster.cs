using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class QuarterMaster
{
    public int Qid { get; set; }

    public string Title { get; set; } = null!;

    public string FromMonth { get; set; } = null!;

    public string EndMonth { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? CycleId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual AppraisalCycleMaster? Cycle { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<QuarterlyGoal> QuarterlyGoals { get; set; } = new List<QuarterlyGoal>();

    public virtual ICollection<QuarterlyReview> QuarterlyReviews { get; set; } = new List<QuarterlyReview>();
}
