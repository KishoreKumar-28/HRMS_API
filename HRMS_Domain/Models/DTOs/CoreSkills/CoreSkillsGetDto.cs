using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.CoreSkills
{
    public class CoreSkillsGetDto
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = null!;
        public string Notes { get; set; } = null!;
        public int LevelOfProficiency { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool? IsActive { get; set; }
        public int StatusId { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public string? EditedByName { get; set; }
        public string UserName { get; set; } = string.Empty;        
        public string StatusName { get; set; } = string.Empty;
    }
}
