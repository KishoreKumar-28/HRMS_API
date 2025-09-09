using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Company
{
    public short CompanyId { get; set; }

    public string Name { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AttendanceLocation> AttendanceLocations { get; set; } = new List<AttendanceLocation>();

    public virtual ICollection<AttendancePolicy> AttendancePolicies { get; set; } = new List<AttendancePolicy>();

    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
