using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualReflectionAnswer
{
    public int AnswerId { get; set; }

    public int AnnualReviewId { get; set; }

    public int QuestionId { get; set; }

    public string AnswerText { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual AnnualReview AnnualReview { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual AnnualReflectionQuestion Question { get; set; } = null!;
}
