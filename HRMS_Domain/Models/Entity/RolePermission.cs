using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class RolePermission
{
    public int RolePermissionId { get; set; }

    public short RoleId { get; set; }

    public int PermissionId { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Permission Permission { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
