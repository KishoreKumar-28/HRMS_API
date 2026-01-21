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
        public bool DisputeStatus { get; set; }
        public bool CanDispute { get; set; }
        public bool IsManagerReview { get; set; }
        public bool EmployeeSignOff { get; set; }
        public string? StatusText { get; set; }
        public int GoalId { get; set; }
        public List<KraWiseReviewGetDto> Reviews { get; set; } = new();
        public WorkforceSignOffGetDto? SignOffComment { get; set; }
        public GoalKraOverallCommentGetDto? EmployeeOverallComment { get; set; }
        public List<GoalKraOverallCommentGetDto> ManagerOverallComments { get; set; } = new();
        public QuarterlyReviewOutcomeGetDto? QuarterlyReviewOutcome { get; set; }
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
        public string StatusName { get; set; } = string.Empty;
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
