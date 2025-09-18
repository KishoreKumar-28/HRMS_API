using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeAttendancePolicy
{
    public int MappingId { get; set; }

    public int UserId { get; set; }

    public int PolicyId { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual AttendancePolicy Policy { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
