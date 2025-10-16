using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Role
{
    public short RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public Guid CompanyId { get; set; }

    public bool? IsSuperAdmin { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<MenuTransaction> MenuTransactions { get; set; } = new List<MenuTransaction>();

    public virtual ICollection<PreviousEmployment> PreviousEmployments { get; set; } = new List<PreviousEmployment>();

    public virtual ICollection<ReimbursementApproval> ReimbursementApprovals { get; set; } = new List<ReimbursementApproval>();

    public virtual ICollection<Reimbursement> Reimbursements { get; set; } = new List<Reimbursement>();

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
