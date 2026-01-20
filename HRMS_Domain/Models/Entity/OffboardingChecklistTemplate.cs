using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class OffboardingChecklistTemplate
{
    public long TemplateId { get; set; }

    public int ClearanceTypeId { get; set; }

    public Guid? CompanyId { get; set; }

    public string ItemLabel { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual ClearanceType ClearanceType { get; set; } = null!;
}
