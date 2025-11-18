using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeType
{
    public int EmpTypeId { get; set; }

    public string EmpTypeName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public Guid? CompanyId { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual ICollection<EmployeePrefixMaster> EmployeePrefixMasters { get; set; } = new List<EmployeePrefixMaster>();

    public virtual ICollection<LeaveEntitlement> LeaveEntitlements { get; set; } = new List<LeaveEntitlement>();

    public virtual ICollection<LeavePolicy> LeavePolicies { get; set; } = new List<LeavePolicy>();

    public virtual ICollection<Mrfmaster> Mrfmasters { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<TempUser> TempUsers { get; set; } = new List<TempUser>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
