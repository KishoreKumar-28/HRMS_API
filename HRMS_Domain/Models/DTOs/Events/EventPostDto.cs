using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventPostDto
    {
        public int PostId { get; set; }
        public Guid CompanyId { get; set; }
        public int BranchId { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        public string? Content { get; set; }
        public string? MediaUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime? EditedAt { get; set; }
    }
}
