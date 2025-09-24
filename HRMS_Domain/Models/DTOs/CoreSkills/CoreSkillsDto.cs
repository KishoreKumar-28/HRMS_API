using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.CoreSkills
{
    public class CoreSkillsDto
    {
        public int? SkillId { get; set; }
        public string SkillName { get; set; } = null!;

        public string Notes { get; set; } = null!;

        public int LevelOfProficiency { get; set; }
        public int UserId { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;
    }
}
