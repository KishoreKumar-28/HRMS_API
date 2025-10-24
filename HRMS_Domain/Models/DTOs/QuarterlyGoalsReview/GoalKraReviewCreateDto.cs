using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class GoalKraReviewCreateDto
    {
        public int KraId { get; set; }
        public short RatingId { get; set; }
        public string? SummaryComment { get; set; }
        public string CommentText { get; set; } = string.Empty;
    }

    public class GoalKraReviewBulkCreateDto
    {
        public int GoalId { get; set; }
        public int QuarterlyReviewId { get; set; }
        public List<GoalKraReviewCreateDto> Reviews { get; set; } = new();
    }
}
