using System;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventDto
    {
        public int EventId { get; set; }
        public Guid CompanyId { get; set; }
        public short BranchId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? EventType { get; set; }
        public string? Location { get; set; }
        public string? Content { get; set; }
        public string? MediaUrl { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public int? RadiusMeters { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
