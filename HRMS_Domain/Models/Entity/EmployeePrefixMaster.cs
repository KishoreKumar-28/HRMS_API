using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeePrefixMaster
{
    public int PrefixId { get; set; }

    public string Prefix { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public int EmpTypeId { get; set; }

    public int Sequence { get; set; }

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual EmployeeType EmpType { get; set; } = null!;
}
