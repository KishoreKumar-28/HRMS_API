using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PayrollEmployee
{
    public long PayrollEmployeeId { get; set; }

    public long PayrollRunId { get; set; }

    public int UserId { get; set; }

    public decimal Gross { get; set; }

    public decimal TotalEarnings { get; set; }

    public decimal TotalDeductions { get; set; }

    public decimal NetPay { get; set; }

    public decimal PayDays { get; set; }

    public decimal Lopdays { get; set; }

    public DateTime CreatedAt { get; set; }

    public decimal? TotalDays { get; set; }

    public virtual ICollection<PayrollDeduction> PayrollDeductions { get; set; } = new List<PayrollDeduction>();

    public virtual ICollection<PayrollEarning> PayrollEarnings { get; set; } = new List<PayrollEarning>();

    public virtual PayrollRun PayrollRun { get; set; } = null!;
}
