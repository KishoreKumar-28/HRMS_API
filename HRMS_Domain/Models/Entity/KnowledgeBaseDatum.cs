using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class KnowledgeBaseDatum
{
    public long KbdataId { get; set; }

    public long KbconfigId { get; set; }

    public string FileName { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? ReasonId { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual KnowledgeBaseConfig Kbconfig { get; set; } = null!;
}
