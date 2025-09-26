using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class QuarterlyReviewDto
    {
        public int Qid { get; set; }
        public string ReviewTitle { get; set; } = string.Empty;
        public string YearRange { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
    }
}
