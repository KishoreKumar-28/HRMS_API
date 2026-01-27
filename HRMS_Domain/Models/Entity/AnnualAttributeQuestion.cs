using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualAttributeQuestion
{
    public int QuestionId { get; set; }

    public int AttributeId { get; set; }

    public string QuestionText { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ICollection<AnnualAttributeResponse> AnnualAttributeResponses { get; set; } = new List<AnnualAttributeResponse>();

    public virtual AnnualAttributeMaster Attribute { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }
}
