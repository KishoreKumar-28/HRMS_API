using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class RatingScoreSummaryDto
    {
        public decimal? EmployeeScore { get; set; }
        public string? EmployeeRating { get; set; } = string.Empty;

        public decimal? ManagerScore { get; set; }
        public string? ManagerRating { get; set; } = string.Empty;
    }
}
