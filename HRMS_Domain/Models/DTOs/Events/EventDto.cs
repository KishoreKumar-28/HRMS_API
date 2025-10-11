using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventDto
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public string? MediaUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        // For HR or Super Admin override
        public Guid? CompanyId { get; set; }
        public short? BranchId { get; set; }

        // For Super Admin bulk
        public List<Guid>? CompanyIds { get; set; }
        public List<short>? BranchIds { get; set; }
    }
}
