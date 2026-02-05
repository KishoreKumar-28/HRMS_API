using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class UserAppraisalCycle
{
    public int UserCycleId { get; set; }

    public int UserId { get; set; }

    public int CycleId { get; set; }

    public bool? IsActive { get; set; }

    public int MappedBy { get; set; }

    public DateTime? MappedAt { get; set; }

    public virtual AppraisalCycleMaster Cycle { get; set; } = null!;

    public virtual User MappedByNavigation { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
