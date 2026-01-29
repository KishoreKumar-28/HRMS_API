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
        public async Task<GenderDistributionDto> GetGenderDistributionAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var usersQuery = _context.Users
                .Where(u => u.CompanyId == companyId && u.IsActive == true);
            if (year.HasValue)
                usersQuery = usersQuery.Where(u => u.JoiningDate.HasValue && u.JoiningDate.Value.Year == year.Value);
            var users = await usersQuery.Include(u => u.Department).ToListAsync(ct);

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
        public async Task<List<DepartmentLeaveDto>> GetLeaveByDepartmentAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var weekStart = today.AddDays(-((int)today.DayOfWeek));
            var monthStart = new DateOnly(today.Year, today.Month, 1);

            var departmentsQuery = _context.Departments.Where(d => d.CompanyId == companyId && d.IsActive);
            if (year.HasValue)
                departmentsQuery = departmentsQuery.Where(d => d.CreatedAt.Year == year.Value);
            var departments = await departmentsQuery.ToListAsync(ct);
            var deptNames = departments.Select(d => d.DepartmentName).ToList();

            var leavesQuery = _context.LeaveTransactions
                .Where(l => l.Emp.CompanyId == companyId && l.IsActive && l.LeaveStatus == LeaveStatusConstants.Approved);
            if (year.HasValue)
                leavesQuery = leavesQuery.Where(l => l.FromDate.Year == year.Value || l.ToDate.Year == year.Value);
            var leaves = await leavesQuery.Include(l => l.Emp).ThenInclude(e => e.Department).ToListAsync(ct);

            var result = new List<DepartmentLeaveDto>();
            foreach (var dept in deptNames)
            {
                var deptLeaves = leaves.Where(l => l.Emp.Department?.DepartmentName == dept);
                int onLeaveToday = deptLeaves.Count(l => l.FromDate <= today && l.ToDate >= today);
                int onLeaveWeek = deptLeaves.Count(l => l.FromDate <= today && l.ToDate >= weekStart);
                int onLeaveMonth = deptLeaves.Count(l => l.FromDate <= today && l.ToDate >= monthStart);

                var usersQuery = _context.Users.Where(u => u.CompanyId == companyId && u.Department != null && u.Department.DepartmentName == dept && u.IsActive == true);
                if (year.HasValue)
                    usersQuery = usersQuery.Where(u => u.JoiningDate.HasValue && u.JoiningDate.Value.Year == year.Value);
                int totalDeptEmployees = await usersQuery.CountAsync(ct);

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
        public async Task<List<ContractTypeDistributionDto>> GetContractTypeDistributionAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var usersQuery = _context.Users
                .Where(u => u.CompanyId == companyId && u.IsActive == true);
            if (year.HasValue)
                usersQuery = usersQuery.Where(u => u.JoiningDate.HasValue && u.JoiningDate.Value.Year == year.Value);
            var users = await usersQuery.Include(u => u.EmpType).ToListAsync(ct);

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
        public async Task<SummaryDto> GetSummaryAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var usersQuery = _context.Users.Where(u => u.CompanyId == companyId && u.IsActive == true);
            if (year.HasValue)
                usersQuery = usersQuery.Where(u => u.RelievedDate.HasValue && u.RelievedDate.Value.Year != year.Value);

            // Get Role Ids for Super Admin, Company Admin, Temp User
            var superAdminRoleId = await _context.Roles
                .Where(r => r.RoleName == "Super Admin")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);
            
            var companyAdminRoleId = await _context.Roles
                .Where(r => r.RoleName == "Company Admin")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            var tempUserRoleId = await _context.Roles
                .Where(r => r.RoleName == "Temp User")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            // Exclude users with these roles
            usersQuery = usersQuery.Where(u => u.RoleId != superAdminRoleId && u.RoleId != companyAdminRoleId && u.RoleId != tempUserRoleId);

            var totalEmployees = await usersQuery.CountAsync(ct);

            var leaveQuery = _context.LeaveTransactions.Where(l => l.Emp.CompanyId == companyId && l.IsActive && l.FromDate <= today && l.ToDate >= today && l.LeaveStatus == LeaveStatusConstants.Approved);
            if (year.HasValue)
                leaveQuery = leaveQuery.Where(l => l.FromDate.Year == year.Value || l.ToDate.Year == year.Value);
            var onLeaveToday = await leaveQuery.CountAsync(ct);

            // FIXED: AttendancePunch doesn't have a navigation property 'Emp'.
            // Join AttendancePunches with Users by EmpId -> UserId and filter by companyId,
            // then count distinct EmpId for punches on 'today'.
            var presentToday = await _context.AttendancePunches
                .Where(a => a.PunchDate == today)
                .Join(
                    _context.Users.Where(u => u.CompanyId == companyId),
                    punch => punch.UserId,
                    user => user.UserId,
                    (punch, user) => punch.UserId
                )
                .Distinct()
                .CountAsync(ct);

            var remoteQuery = _context.WfhTransactions.Where(w => w.Emp.CompanyId == companyId && w.IsActive && w.FromDate <= today && w.ToDate >= today && w.Status == LeaveStatusConstants.Approved);
            if (year.HasValue)
                remoteQuery = remoteQuery.Where(w => w.FromDate.Year == year.Value || w.ToDate.Year == year.Value);
            var remoteWorkersToday = await remoteQuery.CountAsync(ct);

            var deptQuery = _context.Departments.Where(d => d.CompanyId == companyId && d.IsActive);
            if (year.HasValue)
                deptQuery = deptQuery.Where(d => d.CreatedAt.Year == year.Value);
            var activeDepartments = await deptQuery.CountAsync(ct);

            var attritionRate = await GetAttritionRateAsync(companyId, ct, year);
            var headcountGrowth = await GetHeadcountGrowthAsync(companyId, ct, year);

            // CEO Data
            var TotalMrf = await _context.Mrfmasters.CountAsync(ct);
            var MrfOpen = await _context.Mrfmasters
                .Include(m => m.MrfstatusHistories)
                .CountAsync(
                    m => m.CompanyId == companyId &&
                         m.MrfstatusHistories.Any(h => h.Status.StatusAction == "Open"),
                    ct);

            var MrfClosed = await _context.Mrfmasters
                .Include(m => m.MrfstatusHistories)
                .CountAsync(
                    m => m.CompanyId == companyId &&
                         m.MrfstatusHistories.Any(h => h.Status.StatusAction == "Closed"),
                    ct);

            return new SummaryDto
            {
                TotalEmployees = totalEmployees,
                OnLeaveToday = onLeaveToday,
                PresentToday = presentToday,
                RemoteWorkersToday = remoteWorkersToday,
                ActiveDepartments = activeDepartments,
                AttritionRate = attritionRate,
                HeadcountGrowth = headcountGrowth,
                TotalMrf = TotalMrf,
                MrfOpen = MrfOpen,
                MrfClosed = MrfClosed
            };
        }

        /// <inheritdoc />
        public async Task<decimal> GetHeadcountGrowthAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var usersQuery = _context.Users.Where(e => e.CompanyId == companyId && (e.IsActive ?? false));
            if (year.HasValue)
                usersQuery = usersQuery.Where(e => e.JoiningDate.HasValue && e.JoiningDate.Value.Year == year.Value);
            var current = await usersQuery.CountAsync(ct);
            var now = DateTime.UtcNow;
            var lastMonthDateOnly = DateOnly.FromDateTime(now.AddMonths(-1));
            var previousQuery = _context.Users.Where(e => e.CompanyId == companyId && e.JoiningDate != null && e.JoiningDate <= lastMonthDateOnly && (e.IsActive ?? false));
            if (year.HasValue)
                previousQuery = previousQuery.Where(e => e.JoiningDate.HasValue && e.JoiningDate.Value.Year == year.Value);
            var previous = await previousQuery.CountAsync(ct);
            if (previous == 0) return 0.0m;

            return Math.Round(((current - previous) / (decimal)previous) * 100, 1);
        }

        /// <inheritdoc />
        public async Task<decimal> GetAttritionRateAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var oneYearAgo = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1));
            var exitsQuery = _context.EmployeeOffboards.Where(x => x.EmploymentEndDate >= oneYearAgo);
            if (year.HasValue)
                exitsQuery = exitsQuery.Where(x => x.EmploymentEndDate.Year == year.Value);
            var exits = await exitsQuery.CountAsync(ct);

            var startingHeadcountQuery = _context.Users.Where(e => e.CompanyId == companyId && e.JoiningDate != null && e.JoiningDate < oneYearAgo);
            if (year.HasValue)
                startingHeadcountQuery = startingHeadcountQuery.Where(e => e.JoiningDate.HasValue && e.JoiningDate.Value.Year == year.Value);
            var startingHeadcount = await startingHeadcountQuery.CountAsync(ct);

            var currentHeadcountQuery = _context.Users.Where(e => e.CompanyId == companyId && (e.IsActive ?? false));
            if (year.HasValue)
                currentHeadcountQuery = currentHeadcountQuery.Where(e => e.JoiningDate.HasValue && e.JoiningDate.Value.Year == year.Value && e.RelievedDate.HasValue && e.RelievedDate.Value.Year != year.Value);
            var currentHeadcount = await currentHeadcountQuery.CountAsync(ct);

            var avgHeadcount = (startingHeadcount + currentHeadcount) / 2m;
            if (avgHeadcount <= 0) return 0.0m;

            return Math.Round((exits / avgHeadcount) * 100m, 1);
        }

        /// <inheritdoc />
        public async Task<List<MonthlyWorkforceFlowDto>> GetMonthlyWorkforceFlowAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var now = DateTime.UtcNow;
            var months = Enumerable.Range(0, 12)
                .Select(i => now.AddMonths(-i))
                .OrderBy(d => d)
                .ToList();

            var result = new List<MonthlyWorkforceFlowDto>();

            foreach (var month in months)
            {
                if (year.HasValue && month.Year != year.Value) continue;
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
        public async Task<List<MonthlyHeadcountTrendDto>> GetMonthlyHeadcountTrendAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var now = DateTime.UtcNow;
            var months = Enumerable.Range(0, 12)
                .Select(i => now.AddMonths(-i))
                .OrderBy(d => d)
                .ToList();

            var result = new List<MonthlyHeadcountTrendDto>();

            foreach (var month in months)
            {
                if (year.HasValue && month.Year != year.Value) continue;
                var monthName = month.ToString("MMM");
                var headcount = await _context.Users.CountAsync(u => u.CompanyId == companyId && u.JoiningDate.HasValue && u.JoiningDate.Value <= DateOnly.FromDateTime(month) && (u.IsActive ?? true), ct);
                result.Add(new MonthlyHeadcountTrendDto
                {
                    Month = monthName,
                    Headcount = headcount
                });
            }

            return result;
        }

        /// <inheritdoc/>
        public async Task<List<SkillCountDto>> GetSkillsMatrixAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            var usersQuery = _context.Users
                .Where(u => u.CompanyId == companyId && u.IsActive == true);
            if (year.HasValue)
                usersQuery = usersQuery.Where(u => u.JoiningDate.HasValue && u.JoiningDate.Value.Year == year.Value);
            var companyUsers = await usersQuery
                .Select(u => u.UserId)
                .ToListAsync(ct);

            var skillsQuery = _context.CoreSkills.Where(s => companyUsers.Contains(s.UserId));
            if (year.HasValue)
                skillsQuery = skillsQuery.Where(s => s.CreatedAt.Year == year.Value);
            var skills = await skillsQuery
                .GroupBy(s => s.SkillName)
                .Select(g => new SkillCountDto
                {
                    SkillName = g.Key,
                    EmployeesCount = g.Count()
                })
                .ToListAsync(ct);


            var result = new List<SkillCountDto>();
            var allSkills = await _context.CoreSkills
                .Select(s => s.SkillName.ToLower())
                .Distinct()
                .ToListAsync(ct);

            foreach (var skill in allSkills)
            {
                var skillEntry = skills.FirstOrDefault(s => s.SkillName == skill);
                result.Add(new SkillCountDto
                {
                    SkillName = skill.ToUpper(),
                    EmployeesCount = skillEntry?.EmployeesCount ?? 0,
                    EmployeesPercentage = companyUsers.Count > 0 ? Math.Round((skillEntry?.EmployeesCount ?? 0) / (decimal)companyUsers.Count * 100, 2) : 0
                });
            }

            result = result.OrderByDescending(s => s.EmployeesCount).Take(10).ToList();

            return result;
        }

        /// <inheritdoc/>
        public async Task<List<MonthlyBillableVsNonBillableDto>> GetMonthlyBillableVsNonBillablesAsync(Guid companyId, CancellationToken ct, int? year = null)
        {
            // Return mock data for now, filter by year if provided
            var mockData = new List<MonthlyBillableVsNonBillableDto>
            {
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Jan",
                    BillableCount = 40,
                    BillableRatio = 66.7m,
                    NonBillableCount = 20,
                    NonBillableRatio = 33.3m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Feb",
                    BillableCount = 42,
                    BillableRatio = 68.0m,
                    NonBillableCount = 20,
                    NonBillableRatio = 32.0m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Mar",
                    BillableCount = 45,
                    BillableRatio = 69.2m,
                    NonBillableCount = 20,
                    NonBillableRatio = 30.8m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Apr",
                    BillableCount = 43,
                    BillableRatio = 67.2m,
                    NonBillableCount = 21,
                    NonBillableRatio = 32.8m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "May",
                    BillableCount = 44,
                    BillableRatio = 68.8m,
                    NonBillableCount = 20,
                    NonBillableRatio = 31.2m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Jun",
                    BillableCount = 46,
                    BillableRatio = 70.0m,
                    NonBillableCount = 20,
                    NonBillableRatio = 30.0m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Jul",
                    BillableCount = 47,
                    BillableRatio = 71.2m,
                    NonBillableCount = 19,
                    NonBillableRatio = 28.8m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Aug",
                    BillableCount = 48,
                    BillableRatio = 72.0m,
                    NonBillableCount = 19,
                    NonBillableRatio = 28.0m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Sep",
                    BillableCount = 49,
                    BillableRatio = 73.1m,
                    NonBillableCount = 18,
                    NonBillableRatio = 26.9m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Oct",
                    BillableCount = 50,
                    BillableRatio = 74.0m,
                    NonBillableCount = 18,
                    NonBillableRatio = 26.0m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Nov",
                    BillableCount = 51,
                    BillableRatio = 75.0m,
                    NonBillableCount = 17,
                    NonBillableRatio = 25.0m
                },
                new MonthlyBillableVsNonBillableDto
                {
                    Month = "Dec",
                    BillableCount = 52,
                    BillableRatio = 76.5m,
                    NonBillableCount = 16,
                    NonBillableRatio = 23.5m
                }
            };

            if (year.HasValue)
            {
                // TODO: filter by year
                // For mock, just return all
            }
            return await Task.FromResult(mockData);
        }
    }
}
