using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Hrallocation
{
    public int AllocationId { get; set; }

    public int Mrfid { get; set; }

    public int AllocatedTo { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool IsActive { get; set; }

    public Guid? CompanyId { get; set; }

    public short? BranchId { get; set; }

    public bool? IsAssigned { get; set; }

    public virtual User AllocatedToNavigation { get; set; } = null!;

    public virtual Branch? Branch { get; set; }

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual Mrfmaster Mrf { get; set; } = null!;
}
