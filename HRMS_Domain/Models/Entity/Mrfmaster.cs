using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Mrfmaster
{
    public int Mrfid { get; set; }

    public DateTime ReqDate { get; set; }

    public int RequestedBy { get; set; }

    public string PositionName { get; set; } = null!;

    public int NoOfPositions { get; set; }

    public string? Justification { get; set; }

    public DateTime? RequiredBy { get; set; }

    public bool IsBudgeted { get; set; }

    public long? ReasonId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool IsActive { get; set; }

    public string? Mrfnumber { get; set; }

    public Guid? CompanyId { get; set; }

    public short? BranchId { get; set; }

    public string? Experience { get; set; }

    public string? Function { get; set; }

    public decimal? AnnualCtc { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<CandidateScreening> CandidateScreenings { get; set; } = new List<CandidateScreening>();

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Designation? Designation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual EmployeeType? EmploymentType { get; set; }

    public virtual User? ExistingEmployee { get; set; }

    public virtual ICollection<Hrallocation> Hrallocations { get; set; } = new List<Hrallocation>();

    public virtual ICollection<MrfstatusHistory> MrfstatusHistories { get; set; } = new List<MrfstatusHistory>();

    public virtual User? ReportingManager { get; set; }

    public virtual User RequestedByNavigation { get; set; } = null!;

    public virtual Role? Role { get; set; }

    public virtual Team? Team { get; set; }
}
