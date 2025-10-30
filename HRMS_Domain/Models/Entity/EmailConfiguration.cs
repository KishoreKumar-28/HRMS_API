using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmailConfiguration
{
    public long EmailConfigId { get; set; }

    public Guid CompanyId { get; set; }

    public short? BranchId { get; set; }

    public string ModuleName { get; set; } = null!;

    public string? SubModuleName { get; set; }

    public string? Subject { get; set; }

    public string? FromAddress { get; set; }

    public string? ToAddress { get; set; }

    public string? CcAddress { get; set; }

    public string? BccAddress { get; set; }

    public string? Body { get; set; }

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }
}
