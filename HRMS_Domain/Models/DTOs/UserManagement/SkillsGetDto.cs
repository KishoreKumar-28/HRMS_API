using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserManagement
{
    public class LanguageSkillDto
    {
        public string LanguageName { get; set; } = null!;
        public bool CanRead { get; set; }
        public bool CanWrite { get; set; }
        public bool CanSpeak { get; set; }
        public string StatusName { get; set; } = null!;
    }

    public class CoreSkillDto
    {
        public string SkillName { get; set; } = null!;
        public string? Notes { get; set; }
        public int LevelOfProficiency { get; set; }
    }

    public class MembershipGetDto
    {
        public bool? IsMember { get; set; }
        public string? Name { get; set; }
        public string? MembershipNo { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public DateTime? MembershipFrom { get; set; }
        public int? TenureYears { get; set; }
        public int? TenureMonths { get; set; }
        public string? Notes { get; set; }
        public string? StatusName { get; set; }
    }

    public class AchievementDto
    {
        public string Achievement { get; set; } = null!;
        public string AchievementType { get; set; } = null!;
        public string? Notes { get; set; }
        public bool AchievementApplicable { get; set; }
    }

    public class UserSkillProfileDto
    {
        public IEnumerable<LanguageSkillDto> Languages { get; set; } = new List<LanguageSkillDto>();
        public IEnumerable<CoreSkillDto> CoreSkills { get; set; } = new List<CoreSkillDto>();
        public IEnumerable<MembershipGetDto> Memberships { get; set; } = new List<MembershipGetDto>();
        public IEnumerable<AchievementDto> Achievements { get; set; } = new List<AchievementDto>();
    }
}
