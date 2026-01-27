using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class GlobalAnnualMaster
{
    public int GlobalAnnualId { get; set; }

    public Guid CompanyId { get; set; }

    public string TabKey { get; set; } = null!;

    public string TabName { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }
}
