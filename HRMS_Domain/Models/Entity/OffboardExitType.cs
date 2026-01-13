using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class OffboardExitType
{
    public int ExitTypeId { get; set; }

    public string ExitTypeName { get; set; } = null!;

    public string ShortCode { get; set; } = null!;

    public Guid? CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual ICollection<EmployeeOffboard> EmployeeOffboards { get; set; } = new List<EmployeeOffboard>();

    public virtual ICollection<OffboardExitReason> OffboardExitReasons { get; set; } = new List<OffboardExitReason>();
}
