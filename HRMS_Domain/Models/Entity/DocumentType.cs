using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class DocumentType
{
    public int DocumentTypeId { get; set; }

    public string Name { get; set; } = null!;

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public int? ReasonId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<EmployeePreOfferDocument> EmployeePreOfferDocuments { get; set; } = new List<EmployeePreOfferDocument>();
}
