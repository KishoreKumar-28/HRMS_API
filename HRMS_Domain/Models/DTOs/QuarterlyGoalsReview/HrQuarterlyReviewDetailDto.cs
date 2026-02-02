using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class HrQuarterlyReviewDetailDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string? Designation { get; set; }

        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;

        public int QuarterlyReviewId { get; set; }
        public string ReviewTitle { get; set; } = string.Empty;
        public string? YearRange { get; set; }

        public string ApproveStatus { get; set; } = string.Empty;
        public bool EmployeeSignOff { get; set; }

        public List<KraWiseReviewGetDto> Reviews { get; set; } = new();

        public WorkforceSignOffGetDto? SignOffComment { get; set; }
        public GoalKraOverallCommentGetDto? EmployeeOverallComment { get; set; }
        public List<GoalKraOverallCommentGetDto> ManagerOverallComments { get; set; } = new();

        public QuarterlyReviewOutcomeGetDto? NineBoxOutcome { get; set; }
    }
}
