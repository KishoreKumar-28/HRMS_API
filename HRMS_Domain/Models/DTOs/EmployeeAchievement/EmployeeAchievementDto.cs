using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.EmployeeAchievement
{
    public class EmployeeAchievementDto
    {
        public int? AchievementId { get; set; }        
        public bool AchievementApplicable { get; set; }

        public string? Achievement { get; set; } = null!;

        public int? AchievementTypeId { get; set; }

        public string? Notes { get; set; }

        public int UserId { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;

    }
}
