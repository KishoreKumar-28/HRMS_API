using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Company
{
    public short CompanyId { get; set; }

    public string Name { get; set; } = null!;

    public bool? IsActive { get; set; } = true;

    public int? AddedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }
}
