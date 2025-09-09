using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ShiftRoster
{
    public int RosterId { get; set; }

    public int UserId { get; set; }

    public short ShiftId { get; set; }

    public DateOnly RosterDate { get; set; }

    public DateTimeOffset? CustomStartTime { get; set; }

    public DateTimeOffset? CustomEndTime { get; set; }

    public bool IsActive { get; set; }

    public bool IsHoliday { get; set; }

    public bool IsWeekOff { get; set; }

    public bool IsTraining { get; set; }

    public bool IsOnCall { get; set; }

    public string? Notes { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual Shift Shift { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
