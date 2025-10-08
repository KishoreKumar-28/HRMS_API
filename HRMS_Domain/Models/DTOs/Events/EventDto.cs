using System;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventDto
    {
        
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public string MediaUrl { get; set; }
    }
}
