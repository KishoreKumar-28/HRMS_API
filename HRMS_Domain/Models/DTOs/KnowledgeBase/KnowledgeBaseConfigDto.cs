using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.KnowledgeBase
{
    public class KnowledgeBaseConfigDto
    {
        public long KbconfigId { get; set; }

        public int Kbid { get; set; }

        public string ModuleName { get; set; } = null!;
        public string Description { get; set; } = null!;

        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; } = null!;
        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }=string.Empty;
        public DateTime CreatedAt { get; set; }

        public int? EditedBy { get; set; }
        public string EditedByName { get; set; } = string.Empty;
        public DateTime? EditedAt { get; set; }

        public int? ReasonId { get; set; }

    }

    public class KnowledgeConfigCreateDto
    {
      public Guid CompanyId { get; set; }
      public List<int> KBIds { get; set; } = new List<int>();
    }

    public class KnowledgeConfigInDto
    {
        public Guid CompanyId { get; set; }
        public int KBId { get; set; }
    }
    public class KnowledgeConfigUpdateInDto
    {
        public Guid CompanyId { get; set; }
        public int KBId { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;
    }

    public class KnowledgeConfigUpdateDto
    {
        public Guid CompanyId { get; set; }
        public string ReasonToEdit { get; set; }=string.Empty;
        public List<int> KBIds { get; set; } = new List<int>();
    }

    public class KnowledgeBaseConfigGridDto
    {
        public int KBId { get; set; }
        public string ModuleName { get; set; } = null!;
        public string? Description { get; set; }
        public string ParentModuleName { get; set; } = null!;
        public int? ParentId { get; set; }
        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; } = null;
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public List<KnowledgeBaseConfigGridDto> ChildKBMasterDtos { get; set; } = new List<KnowledgeBaseConfigGridDto>();
    }

}
