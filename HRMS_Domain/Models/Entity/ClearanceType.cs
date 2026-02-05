using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ClearanceType
{
    public int ClearanceTypeId { get; set; }

    public string ClearanceName { get; set; } = null!;

    public Guid? CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual ICollection<EmployeeOffboardingClearance> EmployeeOffboardingClearances { get; set; } = new List<EmployeeOffboardingClearance>();

    public virtual ICollection<OffboardingChecklistTemplate> OffboardingChecklistTemplates { get; set; } = new List<OffboardingChecklistTemplate>();
}
