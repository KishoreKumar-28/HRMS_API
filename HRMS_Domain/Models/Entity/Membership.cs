using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Membership
{
    public int MembershipId { get; set; }

    public bool? IsMember { get; set; }

    public string? Name { get; set; }

    public string? MembershipNo { get; set; }

    public string? Category { get; set; }

    public string? SubCategory { get; set; }

    public bool? Status { get; set; }

    public DateTime? MembershipFrom { get; set; }

    public int? MembershipTenureYears { get; set; }

    public int? MembershipTenureMonths { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public long? ReasonId { get; set; }

    public int? UserId { get; set; }

    public bool? IsActive { get; set; }

    public int? StatusId { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual Status? StatusNavigation { get; set; }

    public virtual User? User { get; set; }
}
