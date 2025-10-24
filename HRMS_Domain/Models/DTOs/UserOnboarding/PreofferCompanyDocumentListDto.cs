using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    public class PreofferCompanyDocumentCreateDto
    {
        public Guid CompanyId { get; set; }
        public int DocumentTypeId { get; set; }
        public int CreatedBy { get; set; }
    }
    public class PreofferCompanyDocumentUpdateDto
    {
        public long PreofferCompanyDocId { get; set; }
        public Guid CompanyId { get; set; }                 // safety check against cross-company edits
        public int DocumentTypeId { get; set; }             // new target document type
        public bool? IsActive { get; set; }                 // optional toggle
        public string? ReasonToEdit { get; set; }           // audit reason
        public int EditedBy { get; set; }                   // filled from CurrentUser
    }
    public class PreofferCompanyDocumentListDto
    {
        public long PreofferCompanyDocId { get; set; }
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = string.Empty;
        public int DocumentTypeMasterId { get; set; }
        public string DocumentTypeMasterName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
