using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class DocumentTypeMaster
{
    public int DocumentTypeMasterId { get; set; }

    public string DocumentTypeMasterName { get; set; } = null!;

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime EditedAt { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public string? Type { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<DocumentType> DocumentTypes { get; set; } = new List<DocumentType>();

    public virtual User? EditedByNavigation { get; set; }

    public virtual AuditLog? Reason { get; set; }
}
