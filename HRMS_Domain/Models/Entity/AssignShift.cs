using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AssignShift
{
    public int AssignShiftId { get; set; }

    public int UserId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public short ShiftId { get; set; }

    public List<DateOnly> ShiftDate { get; set; } = null!;

    public long? ReasonId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? EditedBy { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Shift Shift { get; set; } = null!;

    public virtual ICollection<ShiftChangeRequest> ShiftChangeRequests { get; set; } = new List<ShiftChangeRequest>();

    public virtual User User { get; set; } = null!;
}
