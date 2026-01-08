using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.KnowledgeBase
{
    public class KnowledgeBaseDataDto
    {
    }

    public class KnowledgeBaseDataCreateDto
    {
        public int KBId { get; set; }
        public string FileName { get; set; } = null!;
        public string FileUrl { get; set; } = null!;
    }
    public class KnowledgeBaseDataUpdateDto
    {
        public int KBId { get; set; }
        public string FileName { get; set; } = null!;
        public string FileUrl { get; set; } = null!;
        public string ReasonToEdit { get; set; } = null!;
    }

    public class KnowledgeBaseDataGridDto
    {
        public int KBId { get; set; }
        public string ModuleName { get; set; } = null!;
        public string? Description { get; set; }
        public string ParentModuleName { get; set; } = null!;
        public int? ParentId { get; set; }
        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; } = null;
        public string? FileName { get; set; } = null;
        public string? FileUrl { get; set; } = null;
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public List<KnowledgeBaseDataGridDto> ChildKBDataDtos { get; set; } = new List<KnowledgeBaseDataGridDto>();
    }

    public class KnowledgeBaseDatumAuditDto
    {
        public long KbdataId { get; set; }
        public int Kbid { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public int? EditedBy { get; set; }
        public DateTime? EditedAt { get; set; }

        public int? ReasonId { get; set; }
    }
}
