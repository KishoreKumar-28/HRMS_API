using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class QuarterlyReviewPotentialInput
{
    public int PotentialId { get; set; }

    public int QuarterlyReviewId { get; set; }

    public int UserId { get; set; }

    public int ManagerId { get; set; }

    public short PotentialLevel { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User Manager { get; set; } = null!;

    public virtual QuarterlyReview QuarterlyReview { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
