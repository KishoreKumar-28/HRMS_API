using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CostCenter
{
    public long CostCenterId { get; set; }

    public string CostCenterName { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public string CostCenterCode { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;
}
