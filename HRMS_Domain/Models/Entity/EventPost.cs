using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EventPost
{
    public int PostId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public int EventId { get; set; }

    public int UserId { get; set; }

    public string? Content { get; set; }

    public string? MediaUrl { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual Event Event { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
