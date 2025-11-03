using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class MrfPrefixMaster
{
    public int PrefixId { get; set; }

    public string Prefix { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public int? Sequence { get; set; }

    public bool? IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }
}
