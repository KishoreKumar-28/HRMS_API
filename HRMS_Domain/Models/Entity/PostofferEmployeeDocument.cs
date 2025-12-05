using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PostofferEmployeeDocument
{
    public long PostofferEmpDocId { get; set; }

    public long PreofferCompanyDocId { get; set; }

    public int UserId { get; set; }

    public string FilePath { get; set; } = null!;

    public int? DocStatusId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime EditedAt { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public string? FileName { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual Status? DocStatus { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<PostofferApproval> PostofferApprovals { get; set; } = new List<PostofferApproval>();

    public virtual PreofferCompanyDocument PreofferCompanyDoc { get; set; } = null!;

    public virtual AuditLog? Reason { get; set; }

    public virtual User User { get; set; } = null!;
}
