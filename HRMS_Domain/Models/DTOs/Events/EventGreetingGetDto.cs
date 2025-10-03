using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventGreetingGetDto
    {
        public long GreetingId { get; set; }
        public string TemplateName { get; set; } = null!;
        public string EventOptionName { get; set; } = null!;
        public string GreetingMessage { get; set; } = null!;
        public string RenderedTemplate { get; set; } = null!;
        public string SenderName { get; set; } = null!;
        public string RecipientName { get; set; } = null!;
        public string RecipientEmail { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
