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
        public string? ProfileImage { get; set; }

        // 👇 All direct reports
        public List<UserHierarchyDto> DirectReports { get; set; } = new();
    }
    //public class TeamWiseUserDto
    //{
    //    public int TeamId { get; set; }
    //    public string TeamName { get; set; } = string.Empty;

    //    public List<UserHierarchyDto> Users { get; set; } = new();
    //}
    //public class ManagerTeamResponseDto
    //{
    //    public UserHierarchyDto Manager { get; set; } = new();
    //    public List<TeamWiseUserDto> Teams { get; set; } = new();
    //}
    public class TeamWiseUserDto
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;

        // Each team has users
        public List<ManagerTeamResponseDto> Users { get; set; } = new();
    }
    public class ManagerTeamResponseDto
    {
        public UserHierarchyDto User { get; set; } = new();

        public List<TeamWiseUserDto> Teams { get; set; } = new();
    }

    public class UserCardDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public string? TeamName { get; set; }
        public string? DesignationName { get; set; }
        public string? Country { get; set; }
        public string YearsOfExperience { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
    }
}
