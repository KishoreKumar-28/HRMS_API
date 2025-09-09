using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MenuTransaction
{
    public long MenuTransactionId { get; set; }

    public short? RoleId { get; set; }

    public string MenuId { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Role? Role { get; set; }
}
