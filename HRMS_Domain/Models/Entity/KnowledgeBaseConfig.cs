using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class KnowledgeBaseConfig
{
    public long KbconfigId { get; set; }

    public int Kbid { get; set; }

    public Guid CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? ReasonId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual KnowledgeBaseMaster Kb { get; set; } = null!;

    public virtual ICollection<KnowledgeBaseDatum> KnowledgeBaseData { get; set; } = new List<KnowledgeBaseDatum>();
}
