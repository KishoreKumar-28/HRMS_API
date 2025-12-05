using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PostofferApproval
{
    public long PostofferApprovalId { get; set; }

    public long PostofferEmpDocId { get; set; }

    public int? StatusId { get; set; }

    public DateTime? StatusDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime EditedAt { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public string? Comments { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual PostofferEmployeeDocument PostofferEmpDoc { get; set; } = null!;

    public virtual AuditLog? Reason { get; set; }

    public virtual Status? Status { get; set; }
}
