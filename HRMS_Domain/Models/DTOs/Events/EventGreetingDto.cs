using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventGreetingDto
    {
        public int TemplateId { get; set; }
        public int RecipientUserId { get; set; }
        public string GreetingMessage { get; set; } = null!;
    }
}
