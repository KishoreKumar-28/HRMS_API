using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Reimbursement
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public short RoleId { get; set; }

    public int ReimbursementId { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? EditedBy { get; set; }

    public string BillNo { get; set; } = null!;

    public DateOnly BillDate { get; set; }

    public string? BillPeriod { get; set; }

    public string? DocumentUpload { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual User Employee { get; set; } = null!;

    public virtual ICollection<ReimbursementApproval> ReimbursementApprovals { get; set; } = new List<ReimbursementApproval>();

    public virtual ReimbursementMaster ReimbursementNavigation { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
