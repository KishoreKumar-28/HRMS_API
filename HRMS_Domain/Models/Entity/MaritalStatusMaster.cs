using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MaritalStatusMaster
{
    public int MaritalStatusId { get; set; }

    public string MaritalStatusName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual ICollection<MaritalDatum> MaritalData { get; set; } = new List<MaritalDatum>();

    public virtual ICollection<LeavePolicy> LeavePolicies { get; set; } = new List<LeavePolicy>();
}
