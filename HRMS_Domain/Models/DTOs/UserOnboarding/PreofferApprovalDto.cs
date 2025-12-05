using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    

    public partial class PreofferApprovalDto
    {
        public long PreofferApprovalId { get; set; }
        public long PreofferEmpDocId { get; set; }
        public long PreofferCompanyDocId { get; set; }
        public bool IsRequired { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;

        public int DocStatusId { get; set; }
        public string DocStatusName { get; set; } = string.Empty;
        public int DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public DateTime? StatusDate { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }

        public DateTime EditedAt { get; set; }

        public bool IsActive { get; set; }

        public long? ReasonId { get; set; }
        public string Comments { get; set; } = string.Empty;
    }

    public class PreofferApprovalAllUsersDto
    {
        public string MRFNumber { get; set; } = string.Empty;
        public int MRFId { get; set; }
        public int UserId { get; set; }
        public string PositionName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string DocStatusName { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
      
    }

    public class PreofferApprovalUpdateDto
    {
        public string Type { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int StatusId { get; set; }
        public string Comments { get; set; } = string.Empty;
        public List<long> PreofferEmpDocIds { get; set; } = new();
    }

    public class PreofferDocApptovalGetDto
    {
        public int DocumentTypeMasterId { get; set; }
        public string DocumentTypeMasterName { get; set; } = string.Empty;
        public List<PreofferApprovalDto> DocumentTypes { get; set; } = new List<PreofferApprovalDto>();
    }

}
