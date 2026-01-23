using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.DTOs.AppraisalCycle
{
    public class AssignedUserDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public DateTime? MappedAt { get; set; }
    }

    public class AssignedUserPagedDto
    {
        public List<AssignedUserDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
