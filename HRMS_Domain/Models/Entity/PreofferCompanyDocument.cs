using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PreofferCompanyDocument
{
    public long PreofferCompanyDocId { get; set; }

    public int DocumentTypeId { get; set; }

    public Guid CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime EditedAt { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public bool? IsRequired { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User? CreatedByNavigation { get; set; }

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<PostofferEmployeeDocument> PostofferEmployeeDocuments { get; set; } = new List<PostofferEmployeeDocument>();

    public virtual ICollection<PreofferEmployeeDocument> PreofferEmployeeDocuments { get; set; } = new List<PreofferEmployeeDocument>();

    public virtual AuditLog? Reason { get; set; }
}
