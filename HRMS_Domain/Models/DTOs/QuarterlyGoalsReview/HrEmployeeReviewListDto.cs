using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class HrEmployeeReviewListDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; }
        public string? Email { get; set; }

        // Organization Info
        public string? Department { get; set; }
        public string? Designation { get; set; }

        // Review Context
        public int QuarterlyReviewId { get; set; }
        public string ReviewTitle { get; set; } = string.Empty;
        public string? YearRange { get; set; }

        public int? AnnualReviewId { get; set; }

        // Status
        public string Status { get; set; } = string.Empty;

        // Company Info
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
    }
}
