using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ExitInterviewQuestion
{
    public short QuestionId { get; set; }

    public string QuestionText { get; set; } = null!;

    public string QuestionType { get; set; } = null!;

    public bool IsRequired { get; set; }

    public int DisplayOrder { get; set; }

    public Guid? CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual ICollection<ExitInterviewResponse> ExitInterviewResponses { get; set; } = new List<ExitInterviewResponse>();
}
