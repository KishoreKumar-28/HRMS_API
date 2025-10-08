using System;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventDto
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public string MediaUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid? CompanyId { get; set; }
        public short? BranchId { get; set; }

    }
}
