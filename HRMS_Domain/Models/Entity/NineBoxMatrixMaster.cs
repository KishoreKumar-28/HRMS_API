using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class NineBoxMatrixMaster
{
    public int NineBoxId { get; set; }

    public short PerformanceLevel { get; set; }

    public short PotentialLevel { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AnnualReviewNineBoxOutcome> AnnualReviewNineBoxOutcomes { get; set; } = new List<AnnualReviewNineBoxOutcome>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<QuarterlyReviewOutcome> QuarterlyReviewOutcomes { get; set; } = new List<QuarterlyReviewOutcome>();

    public virtual User? UpdatedByNavigation { get; set; }
}
