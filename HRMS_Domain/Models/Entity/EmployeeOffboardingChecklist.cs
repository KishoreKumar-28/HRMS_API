using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeOffboardingChecklist
{
    public long ChecklistId { get; set; }

    public long EmployeeClearanceId { get; set; }

    public string ItemLabel { get; set; } = null!;

    public bool? IsChecked { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual EmployeeOffboardingClearance EmployeeClearance { get; set; } = null!;
}
