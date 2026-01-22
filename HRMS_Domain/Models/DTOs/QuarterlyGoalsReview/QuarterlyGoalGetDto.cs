using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class QuarterlyGoalGetDto
    {
        public int GoalId { get; set; }
        public string GoalTitle { get; set; } = null!;
        public string YearRange { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
        public bool? IsActive { get; set; }
        public string? QuarterTitle { get; set; }
        public string? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public bool ShowField { get; set; }
        public string? StatusText { get; set; }
        public List<GoalKraGetDto> Kras { get; set; } = new();
    }

    public class GoalKraGetDto
    {
        public int Kraid { get; set; }
        public int GoalId { get; set; }
        public int UserId { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string KraTitle { get; set; } = null!;
        public decimal WeightagePercent { get; set; }
        public string KpiDescription { get; set; } = null!;
        public string? MeasurementCriteria { get; set; }
        public string? Remarks { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string? CreatedByUserName { get; set; }
        public string? EditedByUserName { get; set; }

    }

}
