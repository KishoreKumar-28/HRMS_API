using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.KnowledgeBase
{
    public class KnowledgeBaseMasterDto
    {
        public int KBId { get; set; }
        public string ModuleName { get; set; } = null!;
        public string? Description { get; set; }
        public int? ParentId { get; set; }
        public string ParentModuleName { get; set; } = null!;
        public string? ParentDescription { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }  
        public string? ReasonDescription { get; set; }
    }

    public class KnowledgeBaseMasterCreateDto
    {
        public string ModuleName { get; set; } = null!;
        public string? Description { get; set; }
        public int? ParentId { get; set; }
    }

    public class KnowledgeBaseMasterUpdateDto 
    { 
        public int Kbid { get; set; }
        public string ModuleName { get; set; } = null!;
        public string? Description { get; set; }
        public int? ParentId { get; set; }
        public string? ReasonToEdit { get; set; }
    }

    public class KnowledgeBaseMasterGridDto
    {
        public int KBId { get; set; }
        public string ModuleName { get; set; } = null!;
        public string? Description { get; set; }
        public string ParentModuleName { get; set; } = null!;
        public int? ParentId { get; set; }
        public string CreatedByName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public List<KnowledgeBaseMasterGridDto> ChildKBMasterDtos { get; set; } = new List<KnowledgeBaseMasterGridDto>();
    }

}
