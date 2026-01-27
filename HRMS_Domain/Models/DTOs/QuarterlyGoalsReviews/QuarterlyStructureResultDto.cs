namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReviews
{
    public class QuarterlyStructureResultDto
    {
        public int CycleId { get; set; }
        public string CycleName { get; set; } = string.Empty;

        public List<QuarterlyGoalResultDto> Goals { get; set; } = new();
        public List<QuarterlyReviewResultDto> Reviews { get; set; } = new();
    }

    public class QuarterlyGoalResultDto
    {
        public int GoalId { get; set; }
        public int Qid { get; set; }
        public string Title { get; set; } = string.Empty;
        public string YearRange { get; set; } = string.Empty;
    }

    public class QuarterlyReviewResultDto
    {
        public int ReviewId { get; set; }
        public int Qid { get; set; }
        public string Title { get; set; } = string.Empty;
        public string YearRange { get; set; } = string.Empty;
        public bool IsAnnual { get; set; }
    }
}
