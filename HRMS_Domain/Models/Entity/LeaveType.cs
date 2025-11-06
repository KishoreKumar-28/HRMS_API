using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class LeaveType
{
    public int LeaveTypeId { get; set; }

    public string LeaveTypeName { get; set; } = null!;

    public string ShortCode { get; set; } = null!;

    public bool IsPaidLeave { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public Guid? CompanyId { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual ICollection<LeaveEntitlement> LeaveEntitlements { get; set; } = new List<LeaveEntitlement>();

    public virtual ICollection<LeavePolicy> LeavePolicies { get; set; } = new List<LeavePolicy>();

    public virtual ICollection<LeaveTransaction> LeaveTransactions { get; set; } = new List<LeaveTransaction>();
}
