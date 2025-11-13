using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PreofferTemplate
{
    public short PreofferId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public string TemplateUrl { get; set; } = null!;

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool IsActive { get; set; }

    public string? TemplateName { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;
}
