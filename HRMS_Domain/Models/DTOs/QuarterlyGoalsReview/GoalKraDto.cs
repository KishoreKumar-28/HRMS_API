using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class GoalKraDto
    {        
        public string KraTitle { get; set; } = null!;
        public decimal WeightagePercent { get; set; }
        public string KpiDescription { get; set; } = null!;
        public string? MeasurementCriteria { get; set; }
        public string? Remarks { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }

    public class GoalKraBulkCreateDto
    {
        public int GoalId { get; set; }
        public int UserId { get; set; }
        public List<GoalKraDto> Kras { get; set; } = new();
    }
}
