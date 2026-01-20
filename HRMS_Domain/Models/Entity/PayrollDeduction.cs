using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PayrollDeduction
{
    public long PayrollDeductionId { get; set; }

    public long? PayrollEmployeeId { get; set; }

    public string? ComponentCode { get; set; }

    public string? ComponentName { get; set; }

    public decimal Amount { get; set; }

    public virtual PayrollEmployee? PayrollEmployee { get; set; }
}
