using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeePreOfferDocument
{
    public int EmployeeDocumentId { get; set; }

    public int DocumentTypeId { get; set; }

    public string? FilePath { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool? IsActive { get; set; }

    public int? ApproverStatus { get; set; }

    public virtual Status? ApproverStatusNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }
}
