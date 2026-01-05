using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class GoalKraReviewSummaryDto
    {
        public int QuarterlyReviewId { get; set; }
        public string ReviewTitle { get; set; } = string.Empty;
        public string YearRange { get; set; } = string.Empty;
        public string? StatusText { get; set; }
        public int GoalId { get; set; }
        public List<GoalKraReviewItemDto> Reviews { get; set; } = new();
        public WorkforceSignOffGetDto? SignOffComment { get; set; }
        public List<GoalKraOverallCommentGetDto> OverallComments { get; set; } = new();
        public QuarterlyReviewOutcomeGetDto? QuarterlyReviewOutcome { get; set; }
    }

    public class GoalKraReviewItemDto
    {
        public long ReviewId { get; set; }
        public int KraId { get; set; }
        public string KraTitle { get; set; } = string.Empty;
        public decimal WeightagePercent { get; set; }
        public string? KpiDescription { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? EvaluationType { get; set; }
        public short RatingId { get; set; }
        public string RatingName { get; set; } = string.Empty;
        public string? SummaryComment { get; set; }
        public string? StatusName { get; set; }
        public List<GoalKraReviewCommentGetDto> Comments { get; set; } = new();
    }

    public class GoalKraReviewCommentGetDto
    {
        public long CommentId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public string CommentedBy { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
    }

    public class GoalKraOverallCommentGetDto
    {
        public long OverallCommentId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public string CommentedBy { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
    }

    public class WorkforceSignOffGetDto
    {
        public long SignOffId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    } 
}
