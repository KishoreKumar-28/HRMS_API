using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PreofferApproval
{
    public long PreofferApprovalId { get; set; }

    public long PreofferEmpDocId { get; set; }

    public int? ApprovalStatusId { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime EditedAt { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public virtual Status? ApprovalStatus { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual PreofferEmployeeDocument PreofferEmpDoc { get; set; } = null!;

    public virtual AuditLog? Reason { get; set; }
}
