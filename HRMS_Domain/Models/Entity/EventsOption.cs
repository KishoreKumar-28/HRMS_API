using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EventsOption
{
    public short EventsOptionId { get; set; }

    public Guid CompanyId { get; set; }

    public string EventOptionName { get; set; } = null!;

    public long EventAuditLog { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public bool IsActive { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<EventTemplate> EventTemplates { get; set; } = new List<EventTemplate>();
}
