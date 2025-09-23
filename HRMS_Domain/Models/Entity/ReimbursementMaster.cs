using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ReimbursementMaster
{
    public int ReimbursementId { get; set; }

    public int UserId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public string? Description { get; set; }

    public decimal Amount { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? EditedBy { get; set; }

    public string? ReimbursementName { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Reimbursement> Reimbursements { get; set; } = new List<Reimbursement>();

    public virtual User User { get; set; } = null!;
}
