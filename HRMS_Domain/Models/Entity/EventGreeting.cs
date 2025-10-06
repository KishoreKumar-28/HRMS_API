using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EventGreeting
{
    public long GreetingId { get; set; }

    public int TemplateId { get; set; }

    public int SenderUserId { get; set; }

    public int RecipientUserId { get; set; }

    public Guid CompanyId { get; set; }

    public string GreetingMessage { get; set; } = null!;

    public string RenderedTemplate { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual User RecipientUser { get; set; } = null!;

    public virtual User SenderUser { get; set; } = null!;

    public virtual EventTemplate Template { get; set; } = null!;
}
