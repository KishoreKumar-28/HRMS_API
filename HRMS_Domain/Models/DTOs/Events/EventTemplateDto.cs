using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class EventTemplateDto
    {
        public int? TemplateId { get; set; }
        public short EventsOptionId { get; set; }
        public Guid CompanyId { get; set; }
        public string TemplateName { get; set; } = null!;
        public string? PreviewImageUrl { get; set; }
        public string TemplateHtml { get; set; } = null!; 
        public int CreatedBy { get; set; }
    }
}
