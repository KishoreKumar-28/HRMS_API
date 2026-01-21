using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AppraisalCycleMaster
{
    public int CycleId { get; set; }

    public Guid CompanyId { get; set; }

    public string CycleName { get; set; } = null!;

    public DateOnly CycleStartDate { get; set; }

    public DateOnly CycleEndDate { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<QuarterMaster> QuarterMasters { get; set; } = new List<QuarterMaster>();

    public virtual ICollection<UserAppraisalCycle> UserAppraisalCycles { get; set; } = new List<UserAppraisalCycle>();
}
