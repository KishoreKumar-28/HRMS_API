using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    // DTO for returning templates
    public class PreofferTemplateDto
    {
        public short PreofferId { get; set; }
        public Guid CompanyId { get; set; }
        public short BranchId { get; set; }
        public string TemplateUrl { get; set; } = null!;
        public string? TemplateName { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool IsActive { get; set; }
    }

    // Request model for create/update
    public class PreofferTemplateRequest
    {
        public Guid? CompanyId { get; set; }           
        public short BranchId { get; set; }
        public string TemplateUrl { get; set; } = null!;
        public string? TemplateName { get; set; }
        public string? reasonToEdit { get; set; }
    }

}
