using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    public class PreofferEmployeeDocumentCreateDto
    {
        public long PreofferCompanyDocId { get; set; }

        public int UserId { get; set; }

        public string FilePath { get; set; } = null!;

      

    }

    public class PreofferEmployeeDocumentUpdateDto
    {
        public long PreofferEmpDocId { get; set; }
        public long PreofferCompanyDocId { get; set; }

        public int UserId { get; set; }

        public string FilePath { get; set; } = null!;

        public int? DocStatusId { get; set; }
        public string? ReasonToEdit { get; set; }
    }

    public class PreofferEmployeeDocumentDataDto
    {
        public long PreofferEmpDocId { get; set; }

        public long PreofferCompanyDocId { get; set; }

        public int UserId { get; set; }

        public string? UserName { get; set; }

        public string FilePath { get; set; } = null!;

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

        public string? CompanyDocumentName { get; set; }

        public string? Reason { get; set; }
    }
}
