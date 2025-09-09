using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Branch
{
    public short BranchId { get; set; }

    public string BranchName { get; set; } = null!;

    public short CompanyId { get; set; }

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AttendanceLocation> AttendanceLocations { get; set; } = new List<AttendanceLocation>();

    public virtual ICollection<AttendancePolicy> AttendancePolicies { get; set; } = new List<AttendancePolicy>();

    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
