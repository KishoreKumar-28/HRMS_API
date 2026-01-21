using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ExitInterviewResponse
{
    public long ResponseId { get; set; }

    public long OffboardId { get; set; }

    public int EmpId { get; set; }

    public short QuestionId { get; set; }

    public string? AnswerText { get; set; }

    public int? AnswerRating { get; set; }

    public bool? AnswerBoolean { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual EmployeeOffboard Offboard { get; set; } = null!;

    public virtual ExitInterviewQuestion Question { get; set; } = null!;
}
