using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PanelMember
{
    public int Id { get; set; }

    public List<short>? PrimaryMembers { get; set; }

    public List<short>? SecondaryMembers { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public Guid? CompanyId { get; set; }

    public short? BranchId { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual Company? Company { get; set; }
}
