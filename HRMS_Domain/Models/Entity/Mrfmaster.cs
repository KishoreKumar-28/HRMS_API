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

   

    public short? TeamId { get; set; }

    public short? DesignationId { get; set; }

    public short? RoleId { get; set; }

    public string? Location { get; set; }

    public int? ReportingManagerId { get; set; }

    public int? EmploymentTypeId { get; set; }

    public string? Currency { get; set; }

    public string? AnnualCtcfrom { get; set; }

    public string? AnnualCtcto { get; set; }

    public string? PayrollType { get; set; }

    public string? Qualification { get; set; }

    public string? KeyRequirements { get; set; }

    public string? ExperienceFrom { get; set; }

    public string? ExperienceTo { get; set; }

    public string? JobDescription { get; set; }

    public bool? IsOpenForEmployeeReferral { get; set; }

    public bool? IsOpenForInternalJobPost { get; set; }

    public string? Priority { get; set; }

    public string? HiringType { get; set; }

    public int? ExistingEmployeeId { get; set; }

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
