using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    public class PostofferEmployeeDocumentDto
    {
    }
    public class PostofferEmployeeDocumentCreateDto
    {
        public long PreofferCompanyDocId { get; set; }

        public int UserId { get; set; }

        public string FilePath { get; set; } = null!;

        public string FileName { get; set; } = null!;

    }

    public class PostofferEmployeeDocumentUpdateDto
    {
        public long PostofferEmpDocId { get; set; }
        public long PreofferCompanyDocId { get; set; }

        public int UserId { get; set; }

        public string FilePath { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public int? DocStatusId { get; set; }
        public string? ReasonToEdit { get; set; }
    }

    public class PostofferEmployeeDocumentDataDto
    {
        public long PostofferEmpDocId { get; set; }

        public long PreofferCompanyDocId { get; set; }
        public int DocumentTypeId { get; set; }
        public bool IsRequired { get; set; }
        public int DocumentTypMastereId { get; set; }
        public int UserId { get; set; }

        public string? UserName { get; set; }

        public string FilePath { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public int? DocStatusId { get; set; }

        public string? DocStatusName { get; set; }

        public int? CreatedBy { get; set; }

        public string? CreatedByName { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? EditedBy { get; set; }

        public string? EditedByName { get; set; }

        public DateTime EditedAt { get; set; }

        public bool IsActive { get; set; }

        public long? ReasonId { get; set; }

        public string? DocumentTypeName { get; set; }

        public string? Reason { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
    }

    public class PostofferEmployeeDocGetDto
    {
        public int DocumentTypeMasterId { get; set; }
        public string DocumentTypeMasterName { get; set; } = string.Empty;
        public List<PostofferEmployeeDocumentDataDto> DocumentTypes { get; set; } = new List<PostofferEmployeeDocumentDataDto>();
    }

}
