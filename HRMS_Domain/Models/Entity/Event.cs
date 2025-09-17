using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Event
{
    public int EventId { get; set; }

    public Guid CompanyId { get; set; }

    public short? BranchId { get; set; }

    public int? UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? EventType { get; set; }

    public string? Location { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public bool? IsActive { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public int? RadiusMeters { get; set; }

    public string? Content { get; set; }

    public string? MediaUrl { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<EventAttendee> EventAttendees { get; set; } = new List<EventAttendee>();

    public virtual ICollection<EventPost> EventPosts { get; set; } = new List<EventPost>();

    public virtual User? User { get; set; }
}
