using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Wfhpolicy
{
    public long WfhpolicyId { get; set; }

    public long GradeId { get; set; }

    public Guid CompanyId { get; set; }

    public short? MaxWfhperMonth { get; set; }

    public short? MaxWfhperYear { get; set; }

    public bool RequiresManagerApproval { get; set; }

    public bool IsWeekendAllowed { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual EmployeeGrade Grade { get; set; } = null!;
}
