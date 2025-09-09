using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Shift
{
    public short ShiftId { get; set; }

    public string ShiftName { get; set; } = null!;

    public decimal StartTime { get; set; }

    public decimal EndTime { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AssignShift> AssignShifts { get; set; } = new List<AssignShift>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<ShiftRoster> ShiftRosters { get; set; } = new List<ShiftRoster>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
