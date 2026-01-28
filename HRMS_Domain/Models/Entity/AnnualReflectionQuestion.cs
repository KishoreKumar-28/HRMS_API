using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualReflectionQuestion
{
    public int QuestionId { get; set; }

    public Guid CompanyId { get; set; }

    public string QuestionText { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AnnualReflectionAnswer> AnnualReflectionAnswers { get; set; } = new List<AnnualReflectionAnswer>();

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }
}
