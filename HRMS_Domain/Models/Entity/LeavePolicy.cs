using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class LeavePolicy
{
    public long LeavePolicyId { get; set; }

    public int EmpTypeId { get; set; }

    public int LeaveTypeId { get; set; }

    public decimal YearlyLeaveLimit { get; set; }

    public Guid CompanyId { get; set; }

    public short? BranchId { get; set; }

    public string? Gender { get; set; }

    public bool IsMonthlyCredit { get; set; }

    public decimal? MonthlyCredit { get; set; }

    public string CarryForwardType { get; set; } = null!;

    public short? CarryForwardExpiry { get; set; }

    public string ExpiryType { get; set; } = null!;

    public short? ExpiryPeriod { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public bool AllowFutureDate { get; set; }

    public bool IsSandwichCheck { get; set; }

    public long GradeId { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public bool RequiresManagerApproval { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual EmployeeType EmpType { get; set; } = null!;

    public virtual EmployeeGrade Grade { get; set; } = null!;

    public virtual LeaveType LeaveType { get; set; } = null!;

    public virtual ICollection<MaritalStatusMaster> MaritalStatuses { get; set; } = new List<MaritalStatusMaster>();
}
