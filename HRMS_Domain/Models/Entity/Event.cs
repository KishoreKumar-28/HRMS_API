using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Event
{
    public int EventId { get; set; }

    public List<short>? BranchId { get; set; }

    public int? UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? EventType { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool? IsActive { get; set; }

    public string? MediaUrl { get; set; }

    public List<Guid> CompanyId { get; set; } = null!;

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? CreatedByRole { get; set; }

    public virtual ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();

    public virtual User? User { get; set; }
}
