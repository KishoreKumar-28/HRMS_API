using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AnnualAttributeMaster
{
    public int AttributeId { get; set; }

    public Guid CompanyId { get; set; }

    public string AttributeName { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? CreatedBy { get; set; }

    public virtual ICollection<AnnualAttributeQuestion> AnnualAttributeQuestions { get; set; } = new List<AnnualAttributeQuestion>();

    public virtual Company Company { get; set; } = null!;

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }
}
