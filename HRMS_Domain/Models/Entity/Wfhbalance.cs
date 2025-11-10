using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class WfhBalance
{
    public long WfhBalanceId { get; set; }

    public int EmpId { get; set; }

    public short Year { get; set; }

    public short Month { get; set; }

    public decimal WfhUsedInMonth { get; set; }

    public decimal WfhUsedInYear { get; set; }

    public decimal Balance { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual User Emp { get; set; } = null!;
}
