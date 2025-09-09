using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceException
{
    public int ExceptionId { get; set; }

    public int UserId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public int ExceptionTypeId { get; set; }

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public int? ResolvedBy { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public string? ResolutionComments { get; set; }

    public bool IsAutoResolvable { get; set; }

    public string? AutoResolutionRule { get; set; }

    public List<string>? SupportingDocumentUrls { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual ExceptionTypeMaster ExceptionType { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
