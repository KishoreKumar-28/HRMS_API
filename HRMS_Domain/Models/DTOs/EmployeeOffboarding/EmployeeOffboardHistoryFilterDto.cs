using System;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Filter and pagination parameters for offboarding history queries.
    /// </summary>
    public class EmployeeOffboardHistoryFilterDto
    {
        public int? EmpId { get; set; }
        public string? OffboardingStatus { get; set; }
        public int? ExitTypeId { get; set; }
        public Guid? CompanyId { get; set; }
        public int? TeamId { get; set; }
        public int? ReportingManagerId { get; set; }
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// Optional search term to filter history by employee name, code, department, etc.
        /// </summary>
        public string? SearchTerm { get; set; }
    }
}
