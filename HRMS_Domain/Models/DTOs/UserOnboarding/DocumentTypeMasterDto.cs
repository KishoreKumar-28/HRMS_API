using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    public class DocumentTypeMasterCreateDto
    {
        public string DocumentTypeMasterName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

    }
    public class DocumentTypeMasterUpdateDto
    {
        public int DocumentTypeMasterId { get; set; }
        public string DocumentTypeMasterName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? ReasonToEdit { get; set; }
    }
    public class DocumentTypeMasterLoadDto
    {
        public int DocumentTypeMasterId { get; set; }
        public string DocumentTypeMasterName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime EditedAt { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }

        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }

        public long? ReasonId { get; set; }
        public string? Reason { get; set; }
    }

    public class DocumentTypeMasterGetDto
    {
        public int DocumentTypeMasterId { get; set; }
        public string DocumentTypeMasterName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public List<DocumentTypeGetDto> DocumentTypes { get; set; } = new List<DocumentTypeGetDto>();
    }
    public class DocumentTypeGetDto 
    {         
        public int DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
