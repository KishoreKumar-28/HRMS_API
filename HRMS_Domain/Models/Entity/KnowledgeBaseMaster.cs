using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class KnowledgeBaseMaster
{
    public int Kbid { get; set; }

    public string ModuleName { get; set; } = null!;

    public string? Description { get; set; }

    public int? ParentId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? ReasonId { get; set; }

    public Guid? CompanyId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<KnowledgeBaseMaster> InverseParent { get; set; } = new List<KnowledgeBaseMaster>();

    public virtual ICollection<KnowledgeBaseConfig> KnowledgeBaseConfigs { get; set; } = new List<KnowledgeBaseConfig>();

    public virtual ICollection<KnowledgeBaseDatum> KnowledgeBaseData { get; set; } = new List<KnowledgeBaseDatum>();

    public virtual KnowledgeBaseMaster? Parent { get; set; }
}
