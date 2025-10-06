using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class LeavePolicy
{
    public long LeavePolicyId { get; set; }

    public int EmpTypeId { get; set; }

    public int LeaveTypeId { get; set; }

    public decimal YearlyLeaveLimit { get; set; }

    public bool IsCarryForward { get; set; }

    public short MaxCarryForwardInMonths { get; set; }

    public bool IsMonthlyCredit { get; set; }

    public decimal MonthlyCredit { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual EmployeeType EmpType { get; set; } = null!;

    public virtual LeaveType LeaveType { get; set; } = null!;
}
