using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class TemplateMaster
{
    public int TemplateId { get; set; }

    public int TemplateTypeId { get; set; }

    public string Name { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public short? BranchId { get; set; }

    public string TemplateUrl { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual TemplateTypeMaster TemplateType { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }
}
