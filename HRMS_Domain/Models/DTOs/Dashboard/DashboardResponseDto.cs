namespace HRMS_Domain.Models.DTOs.Dashboard
{
    public class DashboardResponseDto
    {
        public SummaryDto Summary { get; set; } = new();
        public GenderDistributionDto GenderDistribution { get; set; } = new();
        public List<DepartmentLeaveDto> LeaveByDepartment { get; set; } = [];
        public StrategyMetricsDto? StrategyMetrics { get; set; } = null; // only for CEO (or elevated roles)
    }
    public sealed class SummaryDto
    {
        public int TotalEmployees { get; set; }
        public int OnLeaveToday { get; set; }
        public int PresentToday { get; set; }
        public int RemoteWorkersToday { get; set; }
        public int ActiveDepartments { get; set; }
        public decimal AttritionRate { get; set; }    
        public decimal HeadcountGrowth { get; set; } 
    }

    public sealed class GenderDistributionDto
    {
        public int TotalMaleCount { get; set; }
        public int TotalMalePercentage { get; set; }
        public int TotalFemaleCount { get; set; }
        public int TotalFemalePercentage { get; set; }

        public List<DepartmentWiseGenderDistributionDto> DepartmentWiseDistribution { get; set; } = [];
    }

    public sealed class DepartmentWiseGenderDistributionDto
    {
        public string Department { get; set; } = "";
        public int MaleCount { get; set; }
        public int MalePercentage { get; set; }
        public int FemaleCount { get; set; }
        public int FemalePercentage { get; set; }
    }

    public sealed class DepartmentLeaveDto
    {
        public decimal LeaveRatioComparedWithYesterday  { get; set; }
        public string Department { get; set; } = "";
        public int OnLeave { get; set; }
    }

    public sealed class StrategyMetricsDto
    {
        public int MrfOpen { get; set; }
        public int MrfClosed { get; set; }
        public int BillableResources { get; set; }
        public int NonBillableResources { get; set; }
        public List<SkillCountDto> SkillsMatrix { get; set; } = [];
    }

    public sealed class SkillCountDto
    {
        public string Skill { get; set; } = "";
        public int EmployeesCount { get; set; }
    }
}
