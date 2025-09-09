using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.EmployeeAchievement
{
    public class EmployeeArchievementGetDto
    {
        public int AchievementId { get; set; }
        public bool AchievementApplicable { get; set; }
        public string Achievement { get; set; } = null!;
        public int AchievementTypeId { get; set; }
        public string AchievementTypeName { get; set; }
        public string? Notes { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool? IsAchievement { get; set; }
        public bool? IsActive { get; set; }
        public int StatusId { get; set; } 
        public string StatusName { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public string? EditedByName { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string ReasonText { get; set; } = string.Empty;
    }
}
