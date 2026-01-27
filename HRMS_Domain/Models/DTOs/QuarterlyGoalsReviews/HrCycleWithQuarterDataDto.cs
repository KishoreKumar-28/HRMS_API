using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReviews
{
    public class HrCycleWithQuarterDataDto
    {
        public int CycleId { get; set; }
        public string CycleName { get; set; } = string.Empty;
        public DateOnly CycleStartDate { get; set; }
        public DateOnly CycleEndDate { get; set; }

        public List<HrQuarterDataDto> Quarters { get; set; } = new();
    }

    public class HrQuarterDataDto
    {
        public int Qid { get; set; }
        public string QuarterTitle { get; set; } = string.Empty;

        public List<HrQuarterlyGoalDto> Goals { get; set; } = new();
        public List<HrQuarterlyReviewDto> Reviews { get; set; } = new();
    }

    public class HrQuarterlyGoalDto
    {
        public int GoalId { get; set; }
        public string GoalTitle { get; set; } = string.Empty;
        public string YearRange { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class HrQuarterlyReviewDto
    {
        public int ReviewId { get; set; }
        public string ReviewTitle { get; set; } = string.Empty;
        public string YearRange { get; set; } = string.Empty;
        public bool IsAnnual { get; set; }
        public bool IsActive { get; set; }
    }

    public class HrQuarterlyStructurePagedDto
    {
        public List<HrCycleWithQuarterDataDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
