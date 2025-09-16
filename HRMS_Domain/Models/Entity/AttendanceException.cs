using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceException
{
    public long ExceptionId { get; set; }

    public int UserId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public long? PunchId { get; set; }

    public string ExceptionCode { get; set; } = null!;

    public short Severity { get; set; }

    public string? Description { get; set; }

    public bool Resolved { get; set; }

    public int? ResolvedBy { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual AttendancePunch? Punch { get; set; }

    public virtual User User { get; set; } = null!;
}
