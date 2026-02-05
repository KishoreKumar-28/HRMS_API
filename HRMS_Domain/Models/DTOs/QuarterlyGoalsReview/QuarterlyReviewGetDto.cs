using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class QuarterlyReviewGetDto
    {
        public int ReviewId { get; set; }
        public string ReviewTitle { get; set; } = null!;
        public string YearRange { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
        public bool? IsActive { get; set; }
        public bool ShowField { get; set; }
        public string? QuarterTitle { get; set; }
        public string? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? StatusText { get; set; }
        public bool IsAnnualReview { get; set; }
        public int? AnnualReviewId { get; set; }
        public string? MethodChange { get; set; }
    }

    public class ManagerCycleGoalsReviewsDto
    {
        public int CycleId { get; set; }
        public string CycleName { get; set; } = null!;
        public List<QuarterlyGoalGetDto> Goals { get; set; } = new();
        public List<QuarterlyReviewGetDto> Reviews { get; set; } = new();
    }
}
