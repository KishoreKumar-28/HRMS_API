using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class ManagerGoalKraReviewGetDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; }

        public int QuarterlyReviewId { get; set; }
        public string? ReviewTitle { get; set; }
        public string? YearRange { get; set; }

        public string? ApproveStatus { get; set; }
        public List<KraWiseReviewGetDto> Reviews { get; set; } = new();
        public WorkforceSignOffGetDto? SignOffComment { get; set; }
        public List<OverallCommentWithRoleDto> OverallComments { get; set; } = new();
        public QuarterlyReviewOutcomeGetDto? NineBoxOutcome { get; set; }
    }
    public class GoalKraReviewGetDto
    {
        public long ReviewId { get; set; }
        public long KraId { get; set; }
        public string KraTitle { get; set; } = string.Empty;
        public decimal WeightagePercent { get; set; }
        public string? KpiDescription { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? RatingName { get; set; }
        public string? SummaryComment { get; set; }
        public string? StatusName { get; set; }
        public List<GoalKraReviewCommentGetDto> Comments { get; set; } = new();
    }

    public class KraWiseReviewGetDto
    {
        public int KraId { get; set; }
        public string KraTitle { get; set; } = string.Empty;
        public decimal WeightagePercent { get; set; }
        public string? KpiDescription { get; set; }

        public GoalKraReviewDetailDto? EmployeeReview { get; set; }
        public List<GoalKraReviewDetailDto> ManagerReviews { get; set; } = new();
    }

    public class GoalKraReviewDetailDto
    {
        public long ReviewId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string RatingName { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string ReviewerType { get; set; } = string.Empty;

        public List<GoalKraReviewCommentGetDto> Comments { get; set; } = new();
    }

    public class OverallCommentWithRoleDto
    {
        public long OverallCommentId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public string CommentedBy { get; set; } = string.Empty;
        public string CommentedRole { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
    }

}
