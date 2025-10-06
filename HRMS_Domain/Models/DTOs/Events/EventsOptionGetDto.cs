using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventsOptionGetDto
    {
        public short EventsOptionId { get; set; }
        public Guid CompanyId { get; set; }
        public string EventOptionName { get; set; } = string.Empty;        
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool IsActive { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public string? EditedByName { get; set; }
    }
}
