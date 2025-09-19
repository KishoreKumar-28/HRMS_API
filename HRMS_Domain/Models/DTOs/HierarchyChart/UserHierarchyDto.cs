using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.HierarchyChart
{
    public class UserHierarchyDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;

        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public int? TeamId { get; set; }
        public string? TeamName { get; set; }

        public int? DesignationId { get; set; }
        public string? DesignationName { get; set; }

        // 👇 All direct reports
        public List<UserHierarchyDto> DirectReports { get; set; } = new();
    }

}
