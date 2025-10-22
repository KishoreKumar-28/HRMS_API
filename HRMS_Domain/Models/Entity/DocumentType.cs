using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class DocumentType
{
    public int DocumentTypeId { get; set; }

    public int DocumentTypeMasterId { get; set; }

    public string DocumentTypeName { get; set; } = null!;

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime EditedAt { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual DocumentTypeMaster DocumentTypeMaster { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<PreofferCompanyDocument> PreofferCompanyDocuments { get; set; } = new List<PreofferCompanyDocument>();

    public virtual AuditLog? Reason { get; set; }
}
