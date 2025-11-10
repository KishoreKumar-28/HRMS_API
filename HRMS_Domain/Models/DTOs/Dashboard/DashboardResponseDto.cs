namespace HRMS_Domain.Models.DTOs.Dashboard
{
    public class DashboardResponseDto
    {
        public SummaryDto Summary { get; set; } = new();
        public List<GenderDistributionDto> GenderDistribution { get; set; } = new();
        public List<DepartmentLeaveDto> LeaveByDepartment { get; set; } = new();
        public StrategyMetricsDto? StrategyMetrics { get; set; }   // only for CEO (or elevated roles)
    }
    public sealed class SummaryDto
    {
        public int TotalEmployees { get; set; }
        public int OnLeaveToday { get; set; }
        public int PresentToday { get; set; }
        public int RemoteWorkersToday { get; set; }
        public int ActiveDepartments { get; set; }
        public decimal AttritionRate { get; set; }     // fill with your calc or materialized view
        public decimal HeadcountGrowth { get; set; }   // YoY or MoM (your choice)
    }

    public sealed class GenderDistributionDto
    {
        public string Department { get; set; } = "";
        public int Male { get; set; }
        public int Female { get; set; }
        public int Other { get; set; }  // optional
    }

    public sealed class DepartmentLeaveDto
    {
        public string Department { get; set; } = "";
        public int OnLeave { get; set; }
    }

    public sealed class StrategyMetricsDto
    {
        public int MrfOpen { get; set; }
        public int MrfClosed { get; set; }
        public int BillableResources { get; set; }
        public int NonBillableResources { get; set; }
        public List<SkillCountDto> SkillsMatrix { get; set; } = new();
    }

    public sealed class SkillCountDto
    {
        public string Skill { get; set; } = "";
        public int Employees { get; set; }
    }
}
