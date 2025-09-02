using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Branch
{
    public short BranchId { get; set; }

    public string BranchName { get; set; } = null!;

    public short CompanyId { get; set; }

    public bool? IsActive { get; set; } = true;

    public int AddedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }
}
