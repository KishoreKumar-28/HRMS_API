using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeOffboardingClearance
{
    public long EmployeeClearanceId { get; set; }

    public long OffboardId { get; set; }

    public int ClearanceTypeId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CompletedAt { get; set; }

    public int? CompletedBy { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual ClearanceType ClearanceType { get; set; } = null!;

    public virtual ICollection<EmployeeOffboardingChecklist> EmployeeOffboardingChecklists { get; set; } = new List<EmployeeOffboardingChecklist>();

    public virtual EmployeeOffboard Offboard { get; set; } = null!;
}
