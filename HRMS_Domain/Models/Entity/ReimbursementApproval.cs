using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ReimbursementApproval
{
    public int ReimbursementApprovalId { get; set; }

    public int ReimbursementId { get; set; }

    public int EmployeeId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public short RoleId { get; set; }

    public string Status { get; set; } = null!;

    public string? Comments { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public virtual User? ApprovedByNavigation { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual User Employee { get; set; } = null!;

    public virtual Reimbursement Reimbursement { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
