using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class WeekSchedule
{
    public short WeekScheduleId { get; set; }

    public string? ScheduleName { get; set; }

    public string? StartDay { get; set; }

    public string? EndDay { get; set; }

    public bool? IsActive { get; set; }

    public int? AddedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
