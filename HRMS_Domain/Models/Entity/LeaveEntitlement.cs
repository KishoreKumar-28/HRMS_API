using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class LeaveEntitlement
{
    public long LeaveEntitlementId { get; set; }

    public int EmpId { get; set; }

    public int LeaveTypeId { get; set; }

    public int EmpTypeId { get; set; }

    public decimal TotalAllocated { get; set; }

    public decimal? MonthAllocation { get; set; }

    public short Year { get; set; }

    public string LastCreditedMonth { get; set; } = null!;

    public decimal TotalUsed { get; set; }

    public decimal Balance { get; set; }

    public bool IsExpired { get; set; }

    public DateTime? ExpiresOn { get; set; }

    public bool? IsCarryForwardExpired { get; set; }

    public decimal? CarryForward { get; set; }

    public decimal? CarryForwardExpiry { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual User Emp { get; set; } = null!;

    public virtual EmployeeType EmpType { get; set; } = null!;

    public virtual LeaveType LeaveType { get; set; } = null!;
}
