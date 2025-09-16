using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EventType
{
    public short EventTypeId { get; set; }

    public Guid CompanyId { get; set; }

    public string EventName { get; set; } = null!;

    public long EventAuditLog { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public bool IsActive { get; set; }

    public virtual Company Company { get; set; } = null!;
}
