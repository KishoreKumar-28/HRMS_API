using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PreofferEmployeeDocument
{
    public long PreofferEmpDocId { get; set; }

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

    public virtual TempUser? CreatedByNavigation { get; set; }

    public virtual Status? DocStatus { get; set; }

    public virtual TempUser? EditedByNavigation { get; set; }

    public virtual ICollection<PreofferApproval> PreofferApprovals { get; set; } = new List<PreofferApproval>();

    public virtual PreofferCompanyDocument PreofferCompanyDoc { get; set; } = null!;

    public virtual AuditLog? Reason { get; set; }

    public virtual TempUser User { get; set; } = null!;
}
