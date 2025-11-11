using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MenuTransaction
{
    public long MenuTransactionId { get; set; }

    public short? RoleId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public int? MenuId { get; set; }

    public Guid? CompanyId { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Menu? Menu { get; set; }

    public virtual Role? Role { get; set; }
}
