using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class TemplateTypeMaster
{
    public int TemplateTypeId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<TemplateMaster> TemplateMasters { get; set; } = new List<TemplateMaster>();

    public virtual User? UpdatedByNavigation { get; set; }
}
