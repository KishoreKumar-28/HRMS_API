using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeGrade
{
    public long GradeId { get; set; }

    public string GradeCode { get; set; } = null!;

    public string GradeName { get; set; } = null!;

    public string? Description { get; set; }

    public Guid? CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public long? BandId { get; set; }

    public virtual AuditLog? Audit { get; set; }

    public virtual EmployeeBand? Band { get; set; }

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<LeavePolicy> LeavePolicies { get; set; } = new List<LeavePolicy>();

    public virtual ICollection<PreofferEmployeeDetail> PreofferEmployeeDetails { get; set; } = new List<PreofferEmployeeDetail>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<WfhPolicy> WfhPolicies { get; set; } = new List<WfhPolicy>();
}
