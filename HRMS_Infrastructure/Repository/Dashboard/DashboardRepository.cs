using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Infrastructure.Interfaces.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Dashboard
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly HRMSDbContext _context;

        public DashboardRepository(HRMSDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<DashboardResponseDto> GetDashboardAsync(Guid companyId, CancellationToken ct)
        {
            var summary = await GetSummaryAsync(companyId, ct);
            var genderDistribution = await GetGenderDistributionAsync(companyId, ct);
            var leaveByDepartment = await GetLeaveByDepartmentAsync(companyId, ct);
            var contractTypes = await GetContractTypeDistributionAsync(companyId, ct);
            var workforceFlow = await GetMonthlyWorkforceFlowAsync(companyId, ct);
            var headcountTrend = await GetMonthlyHeadcountTrendAsync(companyId, ct);
            var strategyMetrics = await GetStrategyMetricsAsync(companyId, ct);
            return new DashboardResponseDto
            {
                Summary = summary,
                GenderDistribution = genderDistribution,
                LeaveByDepartment = leaveByDepartment,
                ContractTypes = contractTypes,
                WorkforceFlow = workforceFlow,
                HeadcountTrend = headcountTrend,
                StrategyMetrics = strategyMetrics
            };
        }

        /// <inheritdoc />
        public async Task<GenderDistributionDto> GetGenderDistributionAsync(Guid companyId, CancellationToken ct)
        {
            var users = await _context.Users
                .Where(u => u.CompanyId == companyId && u.IsActive == true)
                .Include(u => u.Department)
                .ToListAsync(ct);

            int totalMale = users.Count(u => u.Gender == "Male");
            int totalFemale = users.Count(u => u.Gender == "Female");
            int total = users.Count;
            int malePercent = total > 0 ? (int)Math.Round((double)totalMale / total * 100) : 0;
            int femalePercent = total > 0 ? (int)Math.Round((double)totalFemale / total * 100) : 0;

            var deptWise = users
                .GroupBy(u => u.Department?.DepartmentName ?? "Unknown")
                .Select(g => new DepartmentWiseGenderDistributionDto
                {
                    Department = g.Key,
                    MaleCount = g.Count(u => u.Gender == "Male"),
                    MalePercentage = g.Count() > 0 ? (int)Math.Round((double)g.Count(u => u.Gender == "Male") / g.Count() * 100) : 0,
                    FemaleCount = g.Count(u => u.Gender == "Female"),
                    FemalePercentage = g.Count() > 0 ? (int)Math.Round((double)g.Count(u => u.Gender == "Female") / g.Count() * 100) : 0
                })
                .ToList();

            return new GenderDistributionDto
            {
                TotalMaleCount = totalMale,
                TotalMalePercentage = malePercent,
                TotalFemaleCount = totalFemale,
                TotalFemalePercentage = femalePercent,
                DepartmentWiseDistribution = deptWise
            };
        }

        /// <inheritdoc />
        public async Task<List<DepartmentLeaveDto>> GetLeaveByDepartmentAsync(Guid companyId, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var weekStart = today.AddDays(-((int)today.DayOfWeek));
            var monthStart = new DateOnly(today.Year, today.Month, 1);

            var departments = await _context.Departments.Where(d => d.CompanyId == companyId && d.IsActive).ToListAsync(ct);
            var deptNames = departments.Select(d => d.DepartmentName).ToList();

            var leaves = await _context.LeaveTransactions
                .Where(l => l.Emp.CompanyId == companyId && l.IsActive && l.LeaveStatus == LeaveStatusConstants.Approved)
                .Include(l => l.Emp)
                .ThenInclude(e => e.Department)
                .ToListAsync(ct);

            var result = new List<DepartmentLeaveDto>();
            foreach (var dept in deptNames)
            {
                var deptLeaves = leaves.Where(l => l.Emp.Department?.DepartmentName == dept);
                int onLeaveToday = deptLeaves.Count(l => l.FromDate <= today && l.ToDate >= today);
                int onLeaveWeek = deptLeaves.Count(l => l.FromDate <= today && l.ToDate >= weekStart);
                int onLeaveMonth = deptLeaves.Count(l => l.FromDate <= today && l.ToDate >= monthStart);

                int totalDeptEmployees = await _context.Users.CountAsync(u => u.CompanyId == companyId && u.Department != null && u.Department.DepartmentName == dept && u.IsActive == true, ct);

                result.Add(new DepartmentLeaveDto
                {
                    Department = dept,
                    LeaveRatioToday = totalDeptEmployees > 0 ? Math.Round((decimal)onLeaveToday / totalDeptEmployees * 100, 2) : 0,
                    LeaveRatioWeek = totalDeptEmployees > 0 ? Math.Round((decimal)onLeaveWeek / totalDeptEmployees * 100, 2) : 0,
                    LeaveRatioMonth = totalDeptEmployees > 0 ? Math.Round((decimal)onLeaveMonth / totalDeptEmployees * 100, 2) : 0,
                    OnLeave = onLeaveToday
                });
            }

            return result;
        }

        /// <inheritdoc />
        public async Task<StrategyMetricsDto> GetStrategyMetricsAsync(Guid companyId, CancellationToken ct)
        {
            // TODO: Implement actual logic as needed
            return new StrategyMetricsDto
            {
                MrfOpen = 0,
                MrfClosed = 0,
                BillableResources = 0,
                NonBillableResources = 0,
                SkillsMatrix = []
            };
        }

        /// <inheritdoc />
        public async Task<SummaryDto> GetSummaryAsync(Guid companyId, CancellationToken ct)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var totalEmployees = await _context.Users.Where(u => u.CompanyId == companyId && u.IsActive == true).CountAsync(ct);
            var onLeaveToday = await _context.LeaveTransactions.Where(l => l.Emp.CompanyId == companyId && l.IsActive && l.FromDate <= today && l.ToDate >= today && l.LeaveStatus == LeaveStatusConstants.Approved).CountAsync(ct);
            var presentToday = totalEmployees - onLeaveToday;
            var remoteWorkersToday = await _context.WfhTransactions.Where(w => w.Emp.CompanyId == companyId && w.IsActive && w.FromDate <= today && w.ToDate >= today && w.Status == LeaveStatusConstants.Approved).CountAsync(ct);
            var activeDepartments = await _context.Departments.Where(d => d.CompanyId == companyId && d.IsActive).CountAsync(ct);
            var attritionRate = await GetAttritionRateAsync(companyId, ct);
            var headcountGrowth = await GetHeadcountGrowthAsync(companyId, ct);

            return new SummaryDto
            {
                TotalEmployees = totalEmployees,
                OnLeaveToday = onLeaveToday,
                PresentToday = presentToday,
                RemoteWorkersToday = remoteWorkersToday,
                ActiveDepartments = activeDepartments,
                AttritionRate = attritionRate,
                HeadcountGrowth = headcountGrowth
            };
        }

        /// <inheritdoc />
        public async Task<decimal> GetHeadcountGrowthAsync(Guid companyId, CancellationToken ct)
        {
            var current = await _context.Users.CountAsync(e => e.CompanyId == companyId && (e.IsActive ?? false), ct);
            var now = DateTime.UtcNow;
            var lastMonthDateOnly = DateOnly.FromDateTime(now.AddMonths(-1));
            var previous = await _context.Users.CountAsync(e => e.CompanyId == companyId && e.JoiningDate != null && e.JoiningDate <= lastMonthDateOnly && (e.IsActive ?? false), ct);
            if (previous == 0) return 0;
            return Math.Round(((current - previous) / (decimal)previous) * 100, 1);
        }

        /// <inheritdoc />
        public async Task<decimal> GetAttritionRateAsync(Guid companyId, CancellationToken ct)
        {
            var oneYearAgo = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1));
            var exits = await _context.EmployeeOffboards.Where(x => x.EmploymentEndDate >= oneYearAgo).CountAsync(ct);
            var startingHeadcount = await _context.Users.Where(e => e.CompanyId == companyId && e.JoiningDate != null && e.JoiningDate < oneYearAgo).CountAsync(ct);
            var currentHeadcount = await _context.Users.Where(e => e.CompanyId == companyId && (e.IsActive ?? false)).CountAsync(ct);
            var avgHeadcount = (startingHeadcount + currentHeadcount) / 2m;
            if (avgHeadcount <= 0) return 0m;
            return Math.Round((exits / avgHeadcount) * 100m, 1);
        }

        /// <inheritdoc />
        public async Task<List<ContractTypeDistributionDto>> GetContractTypeDistributionAsync(Guid companyId, CancellationToken ct)
        {
            // Group users by contract type (EmpType)
            var users = await _context.Users
                .Where(u => u.CompanyId == companyId && u.IsActive == true)
                .Include(u => u.EmpType)
                .ToListAsync(ct);
            var result = users
                .GroupBy(u => u.EmpType?.EmpTypeName ?? "Unknown")
                .Select(g => new ContractTypeDistributionDto
                {
                    ContractType = g.Key,
                    EmployeeCount = g.Count()
                })
                .ToList();
            return result;
        }

        /// <inheritdoc />
        public async Task<List<MonthlyWorkforceFlowDto>> GetMonthlyWorkforceFlowAsync(Guid companyId, CancellationToken ct)
        {
            // Aggregate MRF openings, hirings, and exits per month
            var now = DateTime.UtcNow;
            var months = Enumerable.Range(0, 12)
                .Select(i => now.AddMonths(-i))
                .OrderBy(d => d)
                .ToList();
            var result = new List<MonthlyWorkforceFlowDto>();
            foreach (var month in months)
            {
                var monthName = month.ToString("MMM");
                var openings = await _context.Mrfmasters.CountAsync(m => m.CompanyId == companyId && m.CreatedAt.Month == month.Month && m.CreatedAt.Year == month.Year, ct);
                var hiring = await _context.Users.CountAsync(u => u.CompanyId == companyId && u.JoiningDate.HasValue && u.JoiningDate.Value.Month == month.Month && u.JoiningDate.Value.Year == month.Year, ct);
                var exits = await _context.EmployeeOffboards.CountAsync(e => e.CompanyId == companyId && e.EmploymentEndDate.Month == month.Month && e.EmploymentEndDate.Year == month.Year, ct);
                result.Add(new MonthlyWorkforceFlowDto
                {
                    Month = monthName,
                    Openings = openings,
                    Hiring = hiring,
                    Exits = exits
                });
            }
            return result;
        }

        /// <inheritdoc />
        public async Task<List<MonthlyHeadcountTrendDto>> GetMonthlyHeadcountTrendAsync(Guid companyId, CancellationToken ct)
        {
            // Count active employees per month
            var now = DateTime.UtcNow;
            var months = Enumerable.Range(0, 12)
                .Select(i => now.AddMonths(-i))
                .OrderBy(d => d)
                .ToList();
            var result = new List<MonthlyHeadcountTrendDto>();
            foreach (var month in months)
            {
                var monthName = month.ToString("MMM");
                var headcount = await _context.Users.CountAsync(u => u.CompanyId == companyId && u.JoiningDate.HasValue && u.JoiningDate.Value <= DateOnly.FromDateTime(month) && (u.IsActive ?? false), ct);
                result.Add(new MonthlyHeadcountTrendDto
                {
                    Month = monthName,
                    Headcount = headcount
                });
            }
            return result;
        }
    }
}
