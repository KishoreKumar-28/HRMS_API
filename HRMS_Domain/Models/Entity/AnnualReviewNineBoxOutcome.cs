using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualReviewNineBoxOutcome
{
    public int AnnualNineBoxOutcomeId { get; set; }

    public int AnnualReviewId { get; set; }

    public int EmployeeId { get; set; }

    public int ManagerId { get; set; }

    public short PerformanceLevel { get; set; }

    public short PotentialLevel { get; set; }

    public int NineBoxId { get; set; }

    public string CategoryName { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual AnnualReview AnnualReview { get; set; } = null!;

    public virtual User Employee { get; set; } = null!;

    public virtual User Manager { get; set; } = null!;

    public virtual NineBoxMatrixMaster NineBox { get; set; } = null!;
}
