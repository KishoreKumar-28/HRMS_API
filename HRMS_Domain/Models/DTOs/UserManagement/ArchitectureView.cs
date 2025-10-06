using HRMS_Domain.Models.DTOs.HierarchyChart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserManagement
{
    public class ArchitectureView
    {
        public short DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public List<UserHierarchyDto> Users { get; set; } = new();
    }

    public class CompanyHierarchyDto
    {
        public List<UserHierarchyDto> Ceos { get; set; } = new();
        public List<ArchitectureView> Departments { get; set; } = new();
    }

    public class UserHierarchyDto
    {
        public int UserId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string? ProfileImage { get; set; }
        public int? ReportingTo { get; set; }
        public List<UserHierarchyDto> Reports { get; set; } = new();
    }
}
