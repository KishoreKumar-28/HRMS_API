using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualAttributeResponse
{
    public int ResponseId { get; set; }

    public int AnnualReviewId { get; set; }

    public int QuestionId { get; set; }

    public short? EmployeeRatingId { get; set; }

    public string? EmployeeComment { get; set; }

    public short? ManagerRatingId { get; set; }

    public string? ManagerComment { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual AnnualReview AnnualReview { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual RatingDefinition? EmployeeRating { get; set; }

    public virtual RatingDefinition? ManagerRating { get; set; }

    public virtual AnnualAttributeQuestion Question { get; set; } = null!;
}
