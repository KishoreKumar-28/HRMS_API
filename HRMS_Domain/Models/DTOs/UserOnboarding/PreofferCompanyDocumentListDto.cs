using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    public class PreOffComDocCreateDto
    {
        public Guid CompanyId { get; set; }
        public List<DocumentTypeReqIdDto> Ids { get; set; }
    }

    public class DocumentTypeReqIdDto
    {
        public int DocumentTypeId { get; set; }
        public bool IsRequired { get; set; }
    }

    public class PreofferCompanyDocumentCreateDto
    {
        public Guid CompanyId { get; set; }
        public int DocumentTypeId { get; set; }
        public bool IsRequired { get; set; }
    }
    public class PreofferCompanyDocumentUpdateDto
    {
        public long PreofferCompanyDocId { get; set; }
        public Guid CompanyId { get; set; }                 // safety check against cross-company edits
        public int DocumentTypeId { get; set; }
        public bool IsRequired { get; set; }    // new target document type       // 
        public string? ReasonToEdit { get; set; }           // audit reason
 
    }

    public class PreofferUpdateInDto
    {
        public Guid CompanyId { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;
        public List<DocumentTypeReqIdDto> DocumentTypeIds { get; set; }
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
        public bool IsRequired { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PreofferCompanyDocGetDto
    {
        public int DocumentTypeMasterId { get; set; }
        public string DocumentTypeMasterName { get; set; } = string.Empty;
        public List<PreofferCompanyDocTypeGetDto> DocumentTypes { get; set; } = new List<PreofferCompanyDocTypeGetDto>();
    }
    public class PreofferCompanyDocTypeGetDto
    {
        public long PreofferCompanyDocId { get; set; }
        public int DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public DateTime CreatedAt { get; set; }
    }
   

}
