using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Wfhbalance
{
    public long WfhbalanceId { get; set; }

    public int EmpId { get; set; }

    public short Year { get; set; }

    public short Month { get; set; }

    public decimal WfhusedInMonth { get; set; }

    public decimal WfhusedInYear { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User Emp { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }
}
