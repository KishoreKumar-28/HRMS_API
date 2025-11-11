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
        public async Task<List<GenderDistributionDto>> GetGenderDistributionAsync(Guid companyId, CancellationToken ct)
        {
            // Group by department and count gender distribution
            var query = await _context.Users
                .Where(u => u.CompanyId == companyId)
                .GroupBy(u => u.Department != null ? u.Department.DepartmentName : "Unknown")
                .Select(g => new GenderDistributionDto
                {
                    Department = g.Key ?? "Unknown",
                    Male = g.Count(u => u.Gender == "Male"),
                    Female = g.Count(u => u.Gender == "Female"),
                    Other = g.Count(u => u.Gender == "Other")
                })
                .ToListAsync(ct);
            return query;
        }

        /// <inheritdoc />
        public async Task<List<DepartmentLeaveDto>> GetLeaveByDepartmentAsync(Guid companyId, CancellationToken ct)
        {
            // Group by department and count employees on leave today
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var query = await _context.LeaveTransactions
                .Where(l => l.Emp.CompanyId == companyId && l.IsActive && l.FromDate <= today && l.ToDate >= today)
                .GroupBy(l => l.Emp.Department != null ? l.Emp.Department.DepartmentName : "Unknown")
                .Select(g => new DepartmentLeaveDto
                {
                    Department = g.Key ?? "Unknown",
                    OnLeave = g.Count()
                })
                .ToListAsync(ct);
            return query;
        }

        /// <inheritdoc />
        public async Task<StrategyMetricsDto> GetStrategyMetricsAsync(Guid companyId, CancellationToken ct)
        {
            // Example: fill with zeros, or implement actual logic as needed
            return new StrategyMetricsDto
            {
                MrfOpen = 0,
                MrfClosed = 0,
                BillableResources = 0,
                NonBillableResources = 0,
                SkillsMatrix = new List<SkillCountDto>()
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
            // Our Logic: Headcount Growth = ((Current period headcount - Previous period headcount) ÷ Previous period headcount) × 100

            // Get current active users
            var current = await _context.Users
                .CountAsync(e => e.CompanyId == companyId && (e.IsActive ?? false), ct);

            // Get previous period headcount (last month)
            var now = DateTime.UtcNow;
            var lastMonthDateOnly = DateOnly.FromDateTime(now.AddMonths(-1));

            // Previous: users who joined on or before last month and are still active as of last month
            var previous = await _context.Users
                .CountAsync(e =>
                    e.CompanyId == companyId &&
                    e.JoiningDate != null &&
                    e.JoiningDate <= lastMonthDateOnly &&
                    (e.IsActive ?? false),
                    ct);

            if (previous == 0) return 0;

            return Math.Round(((current - previous) / (decimal)previous) * 100, 1);
        }

        /// <inheritdoc />
        public async Task<decimal> GetAttritionRateAsync(Guid companyId, CancellationToken ct)
        {
            // Our Logic: Attrition Rate = (Employees who left during period) ÷ (Average employees during period) × 100
            var oneYearAgo = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1));

            // 1. Employees who exited in the last 12 months
            var exits = await _context.EmployeeOffboards
                .Where(x => x.EmploymentEndDate >= oneYearAgo)
                .CountAsync(ct);

            // 2. Employee count 12 months ago (headcount at start of period)
            var startingHeadcount = await _context.Users
                .Where(e =>
                    e.CompanyId == companyId &&
                    e.JoiningDate != null &&
                    e.JoiningDate < oneYearAgo
                )
                .CountAsync(ct);

            // 3. Current active headcount (end of period)
            var currentHeadcount = await _context.Users
                .Where(e => e.CompanyId == companyId && (e.IsActive ?? false))
                .CountAsync(ct);

            // 4. Average headcount over period
            var avgHeadcount = (startingHeadcount + currentHeadcount) / 2m;

            if (avgHeadcount <= 0) return 0m;

            // 5. Attrition %
            return Math.Round((exits / avgHeadcount) * 100m, 1);
        }
    }
}
