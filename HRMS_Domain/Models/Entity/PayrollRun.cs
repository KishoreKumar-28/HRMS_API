using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PayrollRun
{
    public long PayrollRunId { get; set; }

    public Guid CompanyId { get; set; }

    public int Month { get; set; }

    public int Year { get; set; }

    public DateTime RunDate { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public short? BranchId { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<PayrollEmployee> PayrollEmployees { get; set; } = new List<PayrollEmployee>();
}
