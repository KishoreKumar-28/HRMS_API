using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class NotificationConfiguration
{
    public long NotificationConfigId { get; set; }

    public Guid CompanyId { get; set; }

    public int? BranchId { get; set; }

    public string ModuleName { get; set; } = null!;

    public string SubModuleName { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Action { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }
}
