using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class WorkforceSignOffCreateDto
    {
        public int QuarterlyReviewId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public int EmployeeUserId { get; set; }
    }
}
