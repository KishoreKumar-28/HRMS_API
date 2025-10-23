using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
   
    public class DocumentTypeLoadDto
    {
        public int DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = string.Empty;
        public int DocumentTypeMasterId { get; set; }
        public string? DocumentTypeMasterName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime EditedAt { get; set; }
        public long? ReasonId { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }

        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public string? Reason { get; set; }
    }

    public class DocumentTypeCreateDto
    {
        public string DocumentTypeName { get; set; } = string.Empty;
        public int DocumentTypeMasterId { get; set; }
        public int CreatedBy { get; set; }
        public long? ReasonId { get; set; }
    }
    public class DocumentTypeUpdateDto
    {
        public int DocumentTypeId { get; set; }
        public int DocumentTypeMasterId { get; set; }
        public string DocumentTypeName { get; set; } = string.Empty;
        public int EditedBy { get; set; }
        public long? ReasonId { get; set; }
        public bool? IsActive { get; set; }
        public string? ReasonToEdit { get; set; }
    }
}
