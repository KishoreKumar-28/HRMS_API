using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class InterviewMode
{
    public short InterviewModeId { get; set; }

    public string InterviewModeName { get; set; } = null!;

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool Isactive { get; set; }

    public int? ReasonId { get; set; }

    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();
}
