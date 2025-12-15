using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class ManagerKraReviewBulkDto
    {
        public int QuarterlyReviewId { get; set; }
        public int EmployeeId { get; set; }        
        public List<ManagerKraReviewItemDto> Reviews { get; set; } = new();
        public string? OverallReplyComment { get; set; }
        public short PotentialLevel { get; set; }
    }

    public class ManagerKraReviewItemDto
    {
        public int ReviewId { get; set; }
        public int KraId { get; set; }
        public short RatingId { get; set; }
        public string? SummaryComment { get; set; }
        public string? CommentText { get; set; }
    }
}
