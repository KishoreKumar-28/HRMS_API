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
        public string? QuarterTitle { get; set; }
        public string? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? StatusText { get; set; }
    }
}
