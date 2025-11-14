using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class GoalKraOverallCommentCreateDto
    {
        public int GoalId { get; set; }
        public int QuarterlyReviewId { get; set; }
        public string CommentText { get; set; } = null!;
        public int RevieweeId { get; set; }
    }
}
