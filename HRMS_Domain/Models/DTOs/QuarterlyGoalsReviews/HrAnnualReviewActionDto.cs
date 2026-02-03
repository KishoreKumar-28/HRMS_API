using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReviews
{
    public class HrAnnualReviewActionDto
    {
        public int AnnualReviewId { get; set; }
        public int EmployeeUserId { get; set; }   
        public string Action { get; set; } = string.Empty;
        public string HrComment { get; set; } = string.Empty;
    }
}
