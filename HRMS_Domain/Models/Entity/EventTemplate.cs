using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EventTemplate
{
    public int TemplateId { get; set; }

    public short EventsOptionId { get; set; }

    public Guid CompanyId { get; set; }

    public string TemplateName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public bool IsActive { get; set; }

    public string TemplateImageUrl { get; set; } = null!;

    public string? TemplateDescription { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<EventGreeting> EventGreetings { get; set; } = new List<EventGreeting>();

    public virtual EventsOption EventsOption { get; set; } = null!;
}
