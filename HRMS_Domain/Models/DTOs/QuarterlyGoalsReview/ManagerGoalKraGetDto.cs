using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterlyGoalsReview
{
    public class ManagerGoalKraGetDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public int GoalId { get; set; }
        public string? GoalTitle { get; set; }
        public string? QuarterTitle { get; set; }
        public string? YearRange { get; set; }
        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? UserStatus { get; set; }      
        public string? ApproveStatus { get; set; }
        public List<GoalKraGetDto> Kras { get; set; } = new();
    }
}
