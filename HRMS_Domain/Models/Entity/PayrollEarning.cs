using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PayrollEarning
{
    public long PayrollEarningId { get; set; }

    public long? PayrollEmployeeId { get; set; }

    public string ComponentCode { get; set; } = null!;

    public string? ComponentName { get; set; }

    public decimal Amount { get; set; }

    public virtual PayrollEmployee? PayrollEmployee { get; set; }
}
