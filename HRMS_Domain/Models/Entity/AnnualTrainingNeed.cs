using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualTrainingNeed
{
    public int TrainingNeedId { get; set; }

    public int AnnualReviewId { get; set; }

    public int TrainingProgramId { get; set; }

    public string? Comments { get; set; }

    public int EntryByUserId { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual AnnualReview AnnualReview { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual User EntryByUser { get; set; } = null!;

    public virtual TrainingProgramMaster TrainingProgram { get; set; } = null!;
}
