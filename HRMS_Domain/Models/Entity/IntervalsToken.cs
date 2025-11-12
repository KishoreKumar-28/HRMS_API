using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class IntervalsToken
{
    public int Id { get; set; }

    public string Base64Token { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;
}
