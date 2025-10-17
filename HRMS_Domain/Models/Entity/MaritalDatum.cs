using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MaritalDatum
{
    public int MaritalInfoId { get; set; }

    public int UserId { get; set; }

    public string? MaritalStatus { get; set; }

    public DateTime? WeddingDate { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public bool? IsActive { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual ICollection<LeavePolicy> LeavePolicies { get; set; } = new List<LeavePolicy>();
}
