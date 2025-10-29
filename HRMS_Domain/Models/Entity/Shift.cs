using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Shift
{
    public short ShiftId { get; set; }

    public string ShiftCode { get; set; } = null!;

    public string ShiftName { get; set; } = null!;

    public decimal StartTime { get; set; }

    public decimal EndTime { get; set; }

    public bool CrossMidnight { get; set; }

    public short BreakMinutes { get; set; }

    public short GraceInMinutes { get; set; }

    public short GraceOutMinutes { get; set; }

    public decimal MinHours { get; set; }

    public decimal MaxHours { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public int ShiftTypeId { get; set; }

    public Guid? CompanyId { get; set; }

    public virtual ICollection<AssignShift> AssignShifts { get; set; } = new List<AssignShift>();

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<ShiftChangeRequest> ShiftChangeRequestCurrentShifts { get; set; } = new List<ShiftChangeRequest>();

    public virtual ICollection<ShiftChangeRequest> ShiftChangeRequestRequestedShifts { get; set; } = new List<ShiftChangeRequest>();

    public virtual ShiftType ShiftType { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
