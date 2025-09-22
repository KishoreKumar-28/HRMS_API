using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventTypeDto
    {
        public short EventTypeId { get; set; }
        public Guid CompanyId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public long EventAuditLog { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public bool IsActive { get; set; }
    }
}
