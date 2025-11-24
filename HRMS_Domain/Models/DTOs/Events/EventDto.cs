using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.DTOs.Events
{

    public class CreateEventDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? MediaUrl { get; set; }

        public List<Guid>? CompanyIds { get; set; }
        public List<short>? BranchIds { get; set; }

        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
    }

    public class UpdateEventDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? MediaUrl { get; set; }

        public List<Guid>? CompanyIds { get; set; }
        public List<short>? BranchIds { get; set; }

        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
    }

    public class EventResponseDto
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? MediaUrl { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }

        public List<Guid>? CompanyIds { get; set; }
        public List<short>? BranchIds { get; set; }

        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }

        public string? CreatedByRole { get; set; }
    }

}
