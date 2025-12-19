using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class QuarterlyReviewOutcomeGetDto
    {
        public decimal PerformanceScore { get; set; }
        public short PerformanceLevel { get; set; }
        public short PotentialLevel { get; set; }
        public int NineBoxId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
