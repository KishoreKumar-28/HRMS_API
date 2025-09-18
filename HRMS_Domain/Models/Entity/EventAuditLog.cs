using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EventAuditLog
{
    public long AuditId { get; set; }

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public string Action { get; set; } = null!;

    public string? Changes { get; set; }

    public int UserId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public DateTime CreatedAt { get; set; }
}
