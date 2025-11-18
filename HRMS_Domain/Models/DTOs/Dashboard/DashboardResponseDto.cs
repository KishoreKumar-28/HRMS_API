namespace HRMS_Domain.Models.DTOs.Dashboard
{
    /// <summary>
    /// Represents the dashboard response data for HRMS.
    /// </summary>
    public class DashboardResponseDto
    {
        /// <summary>
        /// Gets or sets the summary metrics.
        /// </summary>
        public SummaryDto Summary { get; set; } = new();

        /// <summary>
        /// Gets or sets the gender distribution metrics.
        /// </summary>
        public GenderDistributionDto GenderDistribution { get; set; } = new();

        /// <summary>
        /// Gets or sets the leave statistics by department.
        /// </summary>
        public List<DepartmentLeaveDto> LeaveByDepartment { get; set; } = [];

        /// <summary>
        /// Gets or sets the skills matrix.
        /// </summary>
        public List<SkillCountDto> SkillsMatrix { get; set; } = [];

        /// <summary>
        /// Gets or sets the contract type distribution.
        /// </summary>
        public List<ContractTypeDistributionDto> ContractTypes { get; set; } = [];

        /// <summary>
        /// Gets or sets the monthly workforce flow data.
        /// </summary>
        public List<MonthlyWorkforceFlowDto> WorkforceFlow { get; set; } = [];

        /// <summary>
        /// Gets or sets the monthly headcount trend data.
        /// </summary>
        public List<MonthlyHeadcountTrendDto> HeadcountTrend { get; set; } = [];

        /// <summary>
        /// 
        /// </summary>
        public List<MonthlyBillableVsNonBillableDto>? BillableVsNonBillable { get; set; }  = null;
    }

    /// <summary>
    /// Represents summary metrics for the dashboard.
    /// </summary>
    public sealed class SummaryDto
    {
        /// <summary>
        /// Gets or sets the total number of employees.
        /// </summary>
        public int TotalEmployees { get; set; }

        /// <summary>
        /// Gets or sets the number of employees on leave today.
        /// </summary>
        public int OnLeaveToday { get; set; }

        /// <summary>
        /// Gets or sets the number of employees present today.
        /// </summary>
        public int PresentToday { get; set; }

        /// <summary>
        /// Gets or sets the number of remote workers today.
        /// </summary>
        public int RemoteWorkersToday { get; set; }

        /// <summary>
        /// Gets or sets the number of active departments.
        /// </summary>
        public int ActiveDepartments { get; set; }

        /// <summary>
        /// Gets or sets the attrition rate.
        /// </summary>
        public decimal AttritionRate { get; set; }

        /// <summary>
        /// Gets or sets the headcount growth.
        /// </summary>
        public decimal HeadcountGrowth { get; set; }


        #region CEO
        /// <summary>
        /// Gets or sets the number of total MRFs.
        /// </summary>
        public int? TotalMrf { get; set; } = null;

        /// <summary>
        /// Gets or sets the number of open MRFs.
        /// </summary>
        public int? MrfOpen { get; set; } = null;

        /// <summary>
        /// Gets or sets the number of closed MRFs.
        /// </summary>
        public int? MrfClosed { get; set; } = null;

        /// <summary>
        /// Gets or sets the number of billable resources.
        /// </summary>
        public int? BillableResources { get; set; } = null;

        /// <summary>
        /// Gets or sets the number of non-billable resources.
        /// </summary>
        public int? NonBillableResources { get; set; } = null;

        /// <summary>
        /// Gets or sets the number of active clients.
        /// </summary>
        public int? ActiveClients { get; set; } = null;

        /// <summary>
        /// Gets or sets the number of active projects.
        /// </summary>
        public int? ActiveProjects { get; set; } = null;

        /// <summary>
        /// Gets or sets the number of resources in projects.
        /// </summary>
        public int? ResourcesInProjects { get; set; } = null;

        #endregion CEO
    }

    /// <summary>
    /// Represents gender distribution metrics.
    /// </summary>
    public sealed class GenderDistributionDto
    {
        /// <summary>
        /// Gets or sets the total male employee count.
        /// </summary>
        public int TotalMaleCount { get; set; }

        /// <summary>
        /// Gets or sets the total male employee percentage.
        /// </summary>
        public int TotalMalePercentage { get; set; }

        /// <summary>
        /// Gets or sets the total female employee count.
        /// </summary>
        public int TotalFemaleCount { get; set; }

        /// <summary>
        /// Gets or sets the total female employee percentage.
        /// </summary>
        public int TotalFemalePercentage { get; set; }

        /// <summary>
        /// Gets or sets the department-wise gender distribution.
        /// </summary>
        public List<DepartmentWiseGenderDistributionDto> DepartmentWiseDistribution { get; set; } = [];
    }

    /// <summary>
    /// Represents department-wise gender distribution.
    /// </summary>
    public sealed class DepartmentWiseGenderDistributionDto
    {
        /// <summary>
        /// Gets or sets the department name.
        /// </summary>
        public string Department { get; set; } = "";

        /// <summary>
        /// Gets or sets the male employee count.
        /// </summary>
        public int MaleCount { get; set; }

        /// <summary>
        /// Gets or sets the male employee percentage.
        /// </summary>
        public int MalePercentage { get; set; }

        /// <summary>
        /// Gets or sets the female employee count.
        /// </summary>
        public int FemaleCount { get; set; }

        /// <summary>
        /// Gets or sets the female employee percentage.
        /// </summary>
        public int FemalePercentage { get; set; }
    }

    /// <summary>
    /// Represents leave statistics for a department.
    /// </summary>
    public sealed class DepartmentLeaveDto
    {
        /// <summary>
        /// Gets or sets the department name.
        /// </summary>
        public string Department { get; set; } = "";

        /// <summary>
        /// Gets or sets the leave ratio for today.
        /// </summary>
        public decimal LeaveRatioToday  { get; set; }

        /// <summary>
        /// Gets or sets the leave ratio for the current week.
        /// </summary>
        public decimal LeaveRatioWeek  { get; set; }

        /// <summary>
        /// Gets or sets the leave ratio for the current month.
        /// </summary>
        public decimal LeaveRatioMonth  { get; set; }

        /// <summary>
        /// Gets or sets the number of employees on leave.
        /// </summary>
        public int OnLeave { get; set; }
    }

    /// <summary>
    /// Represents a skill and its employee count.
    /// </summary>
    public sealed class SkillCountDto
    {
        /// <summary>
        /// Gets or sets the skill name.
        /// </summary>
        public string SkillName { get; set; } = "";

        /// <summary>
        /// Gets or sets the number of employees with the skill.
        /// </summary>
        public int EmployeesCount { get; set; }
        
        /// <summary>
        /// Gets or sets the percentage of employees with the skill.
        /// </summary>
        public decimal EmployeesPercentage { get; set; }
    }

    /// <summary>
    /// Employee contract type distribution DTO (Employee Types: Full-time, Part-time, Contract, Intern, etc.)
    /// </summary>
    public sealed class ContractTypeDistributionDto
    {
        /// <summary>
        /// Gets or sets the contract type.
        /// </summary>
        public string ContractType { get; set; } = default!;

        /// <summary>
        /// Gets or sets the employee count for the contract type.
        /// </summary>
        public int EmployeeCount { get; set; }                 
    }

    /// <summary>
    /// Represents monthly workforce flow data.
    /// </summary>
    public sealed class MonthlyWorkforceFlowDto
    {
        /// <summary>
        /// Gets or sets the month (e.g., "Jan", "Feb").
        /// </summary>
        public string Month { get; set; } = default!;

        /// <summary>
        /// Gets or sets the number of MRF openings.
        /// </summary>
        public int Openings { get; set; }

        /// <summary>
        /// Gets or sets the number of new employees joined.
        /// </summary>
        public int Hiring { get; set; }

        /// <summary>
        /// Gets or sets the number of employees exited.
        /// </summary>
        public int Exits { get; set; }
    }

    /// <summary>
    /// Represents monthly headcount trend data.
    /// </summary>
    public sealed class MonthlyHeadcountTrendDto
    {
        /// <summary>
        /// Gets or sets the month (e.g., "Jan", "Feb").
        /// </summary>
        public string Month { get; set; } = default!;

        /// <summary>
        /// Gets or sets the headcount for the month.
        /// </summary>
        public int Headcount { get; set; }
    }

    /// <summary>
    /// Represents monthly billable vs non-billable employee data.
    /// </summary>
    public sealed class MonthlyBillableVsNonBillableDto
    {
        /// <summary>
        /// Gets or sets the month (e.g., "Jan", "Feb").
        /// </summary>
        public string Month { get; set; } = default!;

        /// <summary>
        /// Gets or sets the billable employee count.
        /// </summary>
        public int BillableCount { get; set; }

        /// <summary>
        /// Gets or sets the billable employee ratio.
        /// </summary>
        public decimal BillableRatio { get; set; }

        /// <summary>
        /// Gets or sets the non-billable employee count.
        /// </summary>
        public int NonBillableCount { get; set; }

        /// <summary>
        /// Gets or sets the non-billable employee ratio.
        /// </summary>
        public decimal NonBillableRatio { get; set; }
    }

}
