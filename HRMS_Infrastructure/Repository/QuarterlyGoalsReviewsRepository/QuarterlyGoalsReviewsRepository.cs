using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.QuarterlyGoalsReviewsRepository
{
    public class QuarterlyGoalsReviewsRepository : IQuarterlyGoalsReviewsRepository
    {
        private readonly HRMSDbContext _context;       
        
        public QuarterlyGoalsReviewsRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddGoal(QuarterlyGoal goal, CancellationToken cancellationToken = default)
        {
            _context.QuarterlyGoals.Add(goal);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CanCreateGoalsForQuarterAsync(
    int goalId,
    int userId,
    CancellationToken ct)
        {
            // Load goal + quarter + cycle
            var currentGoal = await _context.QuarterlyGoals
                .Include(g => g.QidNavigation)
                .ThenInclude(q => q.Cycle)
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.GoalId == goalId && g.IsActive == true, ct);

            if (currentGoal == null)
                throw new KeyNotFoundException("Goal not found.");

            var cycle = currentGoal.QidNavigation.Cycle
                ?? throw new InvalidOperationException("Cycle not found.");

            // Load user
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId, ct);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            var joiningDate = user.JoiningDate?.ToDateTime(TimeOnly.MinValue)
                              ?? cycle.CycleStartDate.ToDateTime(TimeOnly.MinValue);

            // Load ordered quarters
            var quarters = await _context.QuarterMasters
                .AsNoTracking()
                .Where(q => q.CycleId == cycle.CycleId && q.IsActive == true)
                .OrderBy(q => q.Qid)
                .ToListAsync(ct);

            // Determine first eligible quarter
            var firstEligibleQuarter = quarters.FirstOrDefault(q =>
            {
                var (_, end) = GetQuarterDateRange(q, cycle);
                return joiningDate <= end;
            });

            if (firstEligibleQuarter == null)
                return false;

            int currentIndex = quarters.FindIndex(q => q.Qid == currentGoal.Qid);
            int firstEligibleIndex = quarters.FindIndex(q => q.Qid == firstEligibleQuarter.Qid);

            // Guard: user trying to create for earlier quarter
            if (currentIndex < firstEligibleIndex)
                return false;

            // First eligible quarter → ALLOW
            if (currentIndex == firstEligibleIndex)
                return true;

            // Validate previous eligible quarter
            var previousQuarter = quarters[currentIndex - 1];

            var allowedStatusIds = await _context.Statuses
                .Where(s =>
                    s.StatusAction == TableConstants.PendingHrManager ||
                    s.StatusAction == TableConstants.Completed)
                .Select(s => s.StatusId)
                .ToListAsync(ct);

            bool previousApproved = await _context.GoalKrareviews
                .AnyAsync(r =>
                    r.QuarterlyReview.Qid == previousQuarter.Qid &&
                    r.Kra.UserId == userId &&
                    r.IsActive == true &&
                    allowedStatusIds.Contains(r.StatusId),
                    ct);

            return previousApproved;
        }


        private (DateTime Start, DateTime End) GetQuarterDateRange(
            QuarterMaster quarter,
            AppraisalCycleMaster cycle)
        {
            int fromMonth = DateTime.ParseExact(
                quarter.FromMonth, "MMM", CultureInfo.InvariantCulture).Month;

            int toMonth = DateTime.ParseExact(
                quarter.EndMonth, "MMM", CultureInfo.InvariantCulture).Month;

            int startYear = cycle.CycleStartDate.Year;
            int endYear = cycle.CycleEndDate.Year;

            int year = fromMonth >= cycle.CycleStartDate.Month
                ? startYear
                : endYear;

            var start = new DateTime(year, fromMonth, 1);
            var end = start.AddMonths(3).AddDays(-1);

            return (start, end);
        }



        public async Task AddReviews(QuarterlyReview review, CancellationToken cancellationToken = default)
        {
            _context.QuarterlyReviews.Add(review);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> GoalsExists(int qId, Guid companyId, string yearRange, CancellationToken cancellationToken = default)
        {
            return await _context.QuarterlyGoals
                .Include(g => g.QidNavigation) // Make sure navigation is loaded
                .AnyAsync(g => g.Qid == qId &&
                g.QidNavigation.CompanyId == companyId &&
                g.YearRange == yearRange, cancellationToken);
        }

        public async Task<bool> ReviewsExists(int qId, Guid companyId, string yearRange, CancellationToken cancellationToken = default)
        {
            return await _context.QuarterlyReviews
        .Include(r => r.QidNavigation) // Make sure navigation is loaded
        .AnyAsync(r => r.Qid == qId &&
                       r.QidNavigation.CompanyId == companyId &&
                       r.YearRange == yearRange, cancellationToken);
        }

        public async Task<QuarterlyGoal?> GetGoalByQuarterAndYearAsync(int qId, string yearRange, CancellationToken ct = default)
        {
            return await _context.QuarterlyGoals
                .FirstOrDefaultAsync(g => g.Qid == qId && g.YearRange == yearRange, ct);
        }

        public async Task<QuarterlyReview?> GetReviewByQuarterAndYearAsync(int qId, string yearRange, CancellationToken ct = default)
        {
            return await _context.QuarterlyReviews
                .FirstOrDefaultAsync(r => r.Qid == qId && r.YearRange == yearRange, ct);
        }

        public async Task UpdateGoal(QuarterlyGoal entity, CancellationToken ct = default)
        {
            _context.QuarterlyGoals.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateReviews(QuarterlyReview entity, CancellationToken ct = default)
        {
            _context.QuarterlyReviews.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        private async Task<int?> GetActiveCycleIdForUserAsync(
            int userId,
            CancellationToken ct = default)
        {
            return await _context.UserAppraisalCycles
                .Where(x => x.UserId == userId && x.IsActive == true)
                .Select(x => (int?)x.CycleId)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<(IEnumerable<QuarterlyGoal> Goals,
                           IEnumerable<QuarterlyReview> Reviews,
                           IEnumerable<GoalKra> Kras,
                           string CompanyName,
                           List<QuarterMaster> Quarters,
                           DateTime FiscalYearStart,
                           DateTime FiscalYearEnd,
                           List<HRMS_Domain.Models.Entity.AnnualReview> AnnualReviews,
                           DateOnly? JoiningDate)>
        GetCurrentYearGoalsAndReviewsAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var today = DateTime.UtcNow;

            var user = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

            if (user == null || user.CompanyId == Guid.Empty)
                return (Enumerable.Empty<QuarterlyGoal>(),
                        Enumerable.Empty<QuarterlyReview>(),
                        Enumerable.Empty<GoalKra>(),
                        string.Empty,
                        new List<QuarterMaster>(),
                        DateTime.MinValue,
                        DateTime.MinValue,
                        new List<HRMS_Domain.Models.Entity.AnnualReview>(),
                        null);

            var companyName = user.Company?.Name ?? string.Empty;
            var cycleId = await GetActiveCycleIdForUserAsync(userId, cancellationToken);

            if (cycleId == null)
                return (Enumerable.Empty<QuarterlyGoal>(),
                        Enumerable.Empty<QuarterlyReview>(),
                        Enumerable.Empty<GoalKra>(),
                        companyName,
                        new List<QuarterMaster>(),
                        DateTime.MinValue,
                        DateTime.MinValue,
                        new List<HRMS_Domain.Models.Entity.AnnualReview>(),
                        user.JoiningDate);

            var cycle = await _context.AppraisalCycleMasters
                .AsNoTracking()
                .FirstAsync(c => c.CycleId == cycleId && c.IsActive == true, cancellationToken);

            var fiscalStart = cycle.CycleStartDate
                .ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

            var fiscalEnd = cycle.CycleEndDate
                .ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

            var quarters = await _context.QuarterMasters
                .AsNoTracking()
                .Where(q => q.CycleId == cycleId &&
                            q.IsActive == true)
                .OrderBy(q => q.Qid)
                .ToListAsync(cancellationToken);

            if (!quarters.Any())
                return (Enumerable.Empty<QuarterlyGoal>(),
                        Enumerable.Empty<QuarterlyReview>(),
                        Enumerable.Empty<GoalKra>(),
                        companyName,
                        new List<QuarterMaster>(),
                        fiscalStart,
                        fiscalEnd,
                        new List<HRMS_Domain.Models.Entity.AnnualReview>(),
                        null);

            var goals = await _context.QuarterlyGoals
                .AsNoTracking()
                .Include(g => g.QidNavigation)
                .Where(g => g.IsActive == true && g.QidNavigation.CycleId == cycleId)
                .OrderBy(g => g.Qid)
                .ToListAsync(cancellationToken);

            var reviews = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .Where(r => r.IsActive == true && r.QidNavigation.CycleId == cycleId)
                .OrderBy(r => r.Qid)
                .ToListAsync(cancellationToken);

            var goalIds = goals.Select(g => g.GoalId).ToList();

            var kras = await _context.GoalKras
                .Include(k => k.Status)
                .Where(k =>
                    k.IsActive == true &&
                    k.UserId == userId &&
                    goalIds.Contains(k.GoalId))
                .ToListAsync(cancellationToken);

            var annualReviews = await _context.AnnualReviews
                .AsNoTracking()
                .Include(a => a.Status)
                .Where(a => a.EmployeeId == userId && a.IsActive == true)
                .ToListAsync(cancellationToken);

            return (goals, reviews, kras, companyName, quarters, fiscalStart, fiscalEnd, annualReviews, user.JoiningDate);
        }


        public async Task<(List<GoalKrareview> Reviews,
                   WorkforceSignOffComment? SignOff)>
GetReviewStatusForListAsync(
    int quarterlyReviewId,
    int userId,
    CancellationToken ct = default)
        {
            var reviews = await _context.GoalKrareviews
                .AsNoTracking()
                .Include(r => r.Status)
                .Include(r => r.Kra)
                .Where(r =>
                    r.QuarterlyReviewId == quarterlyReviewId &&
                    r.IsActive == true &&
                    (
                        (r.Kra.UserId == userId &&
                         r.ReviewerId == userId &&
                         r.EvaluationType == TableConstants.Workforce)

                        || (r.Kra.UserId == userId &&
                            r.EvaluationType == TableConstants.ReportingManager)
                    ))
                .ToListAsync(ct);

            var signOff = await _context.WorkforceSignOffComments
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.QuarterlyReviewId == quarterlyReviewId &&
                    s.UserId == userId &&
                    s.IsActive == true,
                    ct);

            return (reviews, signOff);
        }


        public async Task AddGoalKraAsync(GoalKra entity, CancellationToken ct = default)
        {
            _context.GoalKras.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default)
        {
            return await _context.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusAction == action && s.IsActive == true, ct);
        }

        public async Task<GoalKra?> GetGoalKraByIdAsync(int kraId, int userId, CancellationToken ct = default)
        {
            return await _context.GoalKras
                .FirstOrDefaultAsync(k => k.Kraid == kraId && k.UserId == userId && k.IsActive == true, ct);
        }

        public async Task<User?> GetUserWithManagerAsync(int userId, CancellationToken ct = default)
        {
            return await _context.Users
                .Include(u => u.ReportingToNavigation)
                .Include(u => u.Designation)          
                .FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive == true, ct);
        }

        public async Task UpdateGoalKrasBulkAsync(IEnumerable<GoalKra> kras, CancellationToken ct = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                foreach (var kra in kras)
                {
                    var existing = await _context.GoalKras
                        .FirstOrDefaultAsync(x => x.Kraid == kra.Kraid, ct);

                    if (existing == null)
                        continue;

                    existing.StatusId = kra.StatusId;
                    existing.EditedBy = kra.EditedBy;
                    existing.EditedAt = kra.EditedAt;
                }

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }
        

        // goals employee list for manager
        public async Task<(QuarterlyGoal Goal,
                   List<User> Employees,
                   List<GoalKra> Kras,
                   string CompanyName,
                   Guid CompanyId,
                   int TotalCount)>
GetManagerEmployeesForGoalAsync(
    int managerId,
    int goalId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default)
        {
            var manager = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.UserId == managerId && u.IsActive == true, ct);

            if (manager == null)
                return (null!, new(), new(), string.Empty, Guid.Empty, 0);

            var goal = await _context.QuarterlyGoals
                .Include(g => g.QidNavigation)
                .FirstOrDefaultAsync(g =>
                g.GoalId == goalId &&
                g.IsActive == true,
                ct);

            if (goal == null || goal.QidNavigation?.CycleId == null)
                return (null!, new(), new(), manager.Company!.Name, manager.CompanyId, 0);

            var goalCycleId = goal.QidNavigation.CycleId.Value;

            var employeesQuery =
                from u in _context.Users
                .AsNoTracking()
                .Include(u => u.Department)
                .Include(u => u.Designation)
                join uc in _context.UserAppraisalCycles
                on u.UserId equals uc.UserId
                where
                u.ReportingTo == managerId &&
                u.CompanyId == manager.CompanyId &&
                u.IsActive == true &&
                uc.IsActive == true &&
                uc.CycleId == goalCycleId
                select u;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchPattern = $"%{search.Trim()}%";

                employeesQuery = employeesQuery.Where(u =>
                    EF.Functions.ILike(u.UserName, searchPattern) ||
                    (u.Department != null &&
                     EF.Functions.ILike(u.Department.DepartmentName, searchPattern)) ||
                    (u.Designation != null &&
                     EF.Functions.ILike(u.Designation.DesignationName, searchPattern)));
            }

            int totalCount = await employeesQuery.CountAsync(ct);

            var employees = userId.HasValue && userId > 0
                ? await employeesQuery.Where(u => u.UserId == userId).ToListAsync(ct)
                : await employeesQuery
                    .OrderBy(u => u.UserName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(ct);

            var employeeIds = employees.Select(e => e.UserId).ToList();

            var kras = await _context.GoalKras
                .Include(k => k.Status)
                .Where(k =>
                    k.GoalId == goalId &&
                    k.IsActive == true &&
                    employeeIds.Contains(k.UserId))
                .ToListAsync(ct);

            return (goal, employees, kras, manager.Company!.Name, manager.CompanyId, totalCount);
        }

        // goal's of the employee listing to manager
        public async Task<(QuarterlyGoal Goal,
                   User Employee,
                   List<GoalKra> Kras,
                   string CompanyName,
                   Guid CompanyId)>
GetManagerEmployeeGoalDetailAsync(
    int managerId,
    int goalId,
    int userId,
    CancellationToken ct)
        {
            var manager = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u =>
                u.UserId == managerId &&
                u.IsActive == true,
                ct);

            if (manager == null)
                throw new UnauthorizedAccessException("Invalid manager.");
            

            var goal = await _context.QuarterlyGoals
                .Include(g => g.QidNavigation)
                .FirstOrDefaultAsync(g =>
                g.GoalId == goalId &&
                g.IsActive == true,
                ct);

            if (goal == null || goal.QidNavigation?.CycleId == null)
                throw new InvalidOperationException("Invalid goal or cycle.");

            var goalCycleId = goal.QidNavigation.CycleId.Value;

            var employee = await (from u in _context.Users
                   .Include(u => u.Department)
                   .Include(u => u.Designation)
               join uc in _context.UserAppraisalCycles
                   on u.UserId equals uc.UserId
               where
                   u.UserId == userId &&
                   u.ReportingTo == managerId &&
                   u.IsActive == true &&
                   uc.IsActive == true &&
                   uc.CycleId == goalCycleId
               select u)
               .FirstOrDefaultAsync(ct);

            if (employee == null)
                throw new UnauthorizedAccessException(
                    "Employee does not belong to this appraisal cycle.");

            var kras = await _context.GoalKras
                .Include(k => k.Status)
                .Include(k => k.CreatedByNavigation)
                .Include(k => k.EditedByNavigation)
                .Where(k =>
                    k.GoalId == goalId &&
                    k.UserId == userId &&
                    k.IsActive == true)
                .OrderBy(k => k.CreatedAt)
                .ToListAsync(ct);

            return (goal, employee, kras, manager.Company!.Name, manager.CompanyId);
        }


        public async Task<List<GoalKra>> GetGoalKrasByGoalAndUserAsync(int goalId, int userId, CancellationToken ct = default)
        {
            var goal = await _context.QuarterlyGoals
                .Include(g => g.QidNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(g =>
                g.GoalId == goalId &&
                g.IsActive == true,
                ct);

            if (goal == null || goal.QidNavigation?.CycleId == null)
                return new List<GoalKra>();

            var cycleId = goal.QidNavigation.CycleId.Value;

            // Ensure user belongs to SAME cycle
            bool userInCycle = await _context.UserAppraisalCycles
                .AnyAsync(uc =>
                    uc.UserId == userId &&
                    uc.CycleId == cycleId &&
                    uc.IsActive == true,
                    ct);

            if (!userInCycle)
                return new List<GoalKra>();

            return await _context.GoalKras
                .AsNoTracking()
                .Include(k => k.Goal)
                .Include(k => k.Status)
                .Where(k =>
                    k.GoalId == goalId &&
                    k.UserId == userId &&
                    k.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task<AppraisalCycleMaster?> GetCycleByGoalIdAsync(
            int goalId,
            CancellationToken ct)
        {
            return await _context.QuarterlyGoals
                .Where(g => g.GoalId == goalId && g.QidNavigation != null && g.QidNavigation.Cycle != null)
                .Select(g => g.QidNavigation!.Cycle!)
                .AsNoTracking()
                .FirstOrDefaultAsync(ct);
        }


        public async Task<decimal> GetTotalKraWeightageAsync(int goalId, int userId, CancellationToken ct = default)
        {
            return await _context.GoalKras
                .Where(k => k.GoalId == goalId && k.UserId == userId && k.IsActive == true)
                .SumAsync(k => (decimal?)k.WeightagePercent ?? 0, ct);
        }

        public async Task<(QuarterlyGoal? Goal, List<GoalKra> Kras, string CompanyName)>
            GetGoalWithKrasByUserAsync(int goalId, int userId, CancellationToken ct = default)
        {
            var goal = await _context.QuarterlyGoals
                .Include(g => g.QidNavigation)
                .ThenInclude(q => q.Company)
                .AsNoTracking()
                .FirstOrDefaultAsync(
                g => g.GoalId == goalId && g.IsActive == true,
                ct);

            if (goal == null || goal.QidNavigation?.CycleId == null)
                return (null, new List<GoalKra>(), string.Empty);

            var goalCycleId = goal.QidNavigation.CycleId.Value;

            // Validate that USER belongs to SAME cycle
            bool userInSameCycle = await _context.UserAppraisalCycles
                .AnyAsync(uc =>
                    uc.UserId == userId &&
                    uc.CycleId == goalCycleId &&
                    uc.IsActive == true,
                    ct);

            if (!userInSameCycle)
                return (null, new List<GoalKra>(), string.Empty);

            var kras = await _context.GoalKras
                .AsNoTracking()
                .Include(k => k.Status)
                .Include(k => k.CreatedByNavigation)
                .Include(k => k.EditedByNavigation)
                .Where(k => k.GoalId == goalId && k.UserId == userId && k.IsActive == true)
                .ToListAsync(ct);

            // Get company name for reference
            string companyName = goal.QidNavigation?.Company?.Name ?? string.Empty;

            return (goal, kras, companyName);
        }

        public async Task AddSignOffAsync(WorkforceSignOffComment entity, CancellationToken ct)
        {
            await _context.WorkforceSignOffComments.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> IsSignOffExistsAsync(int quarterlyReviewId, int userId, CancellationToken ct)
        {
            return await _context.WorkforceSignOffComments
                .AnyAsync(x => x.QuarterlyReviewId == quarterlyReviewId
                            && x.UserId == userId
                            && x.IsActive == true, ct);
        }

        public async Task<bool> IsQuarterlyReviewCompletedByManagerAsync(int quarterlyReviewId, int userId, CancellationToken ct)
        {
            var completedStatus = await _context.Statuses
                .Where(s => s.StatusAction == "Completed")
                .Select(s => s.StatusId)
                .FirstOrDefaultAsync(ct);

            if (completedStatus == 0)
                return false;

            return await _context.GoalKrareviews
                .AnyAsync(r => r.QuarterlyReviewId == quarterlyReviewId
                            && r.ReviewerId == userId
                            && r.StatusId == completedStatus
                            && r.IsActive == true, ct);
        }

        public async Task<bool> IsManagerFinalReviewCompletedAsync(int quarterlyReviewId, int employeeId, CancellationToken ct)
        {
            var managerReviewsCompleted = await _context.GoalKrareviews
                .Where(r => r.QuarterlyReviewId == quarterlyReviewId && r.Kra.UserId == employeeId && r.EvaluationType == TableConstants.ReportingManager &&
                (r.Status.StatusAction == TableConstants.PendingWithManager)).AnyAsync(ct);

            if (!managerReviewsCompleted)
                return false;

            var potentialExists = await _context.QuarterlyReviewPotentialInputs
                .AnyAsync(p =>
                    p.QuarterlyReviewId == quarterlyReviewId &&
                    p.UserId == employeeId &&
                    p.IsActive == true, ct);

            return potentialExists;
        }

        #region Quaters1to4

        public async Task<(List<AppraisalCycleMaster> Cycles,
                           List<QuarterMaster> Quarters,
                           IEnumerable<QuarterlyGoal> Goals,
                           IEnumerable<QuarterlyReview> Reviews,
                           string CompanyName,
                           Guid CompanyId)>
        GetManagerQuarterGoalsAndReviewsAsync(
            int managerId,
            CancellationToken cancellationToken = default)
        {
            var manager = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.UserId == managerId, cancellationToken);

            if (manager == null || manager.CompanyId == Guid.Empty)
                return (new(), new(), Enumerable.Empty<QuarterlyGoal>(),
                        Enumerable.Empty<QuarterlyReview>(), string.Empty, Guid.Empty);

            var companyId = manager.CompanyId;
            var companyName = manager.Company?.Name ?? string.Empty;

            var activeCycles = await _context.AppraisalCycleMasters
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && c.IsActive == true)
                .ToListAsync(cancellationToken);

            if (!activeCycles.Any())
                return (new(), new(), Enumerable.Empty<QuarterlyGoal>(),
                        Enumerable.Empty<QuarterlyReview>(), companyName, companyId);

            var cycleIds = activeCycles.Select(c => c.CycleId).ToList();

            var quarters = await _context.QuarterMasters
                .AsNoTracking()
                .Where(q => q.IsActive == true && cycleIds.Contains(q.CycleId!.Value))
                .OrderBy(q => q.CycleId)
                .ThenBy(q => q.Qid)
                .ToListAsync(cancellationToken);

            var goals = await _context.QuarterlyGoals
                .AsNoTracking()
                .Include(g => g.QidNavigation)
                .Where(g =>
                    g.IsActive == true &&
                    cycleIds.Contains(g.QidNavigation.CycleId!.Value))
                .ToListAsync(cancellationToken);

            var reviews = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .Include(r => r.AnnualReviews)
                .Where(r =>
                    r.IsActive == true &&
                    cycleIds.Contains(r.QidNavigation.CycleId!.Value))
                .ToListAsync(cancellationToken);

            return (activeCycles, quarters, goals, reviews, companyName, companyId);
        }


        #endregion



        #region RatingDefinition
        public async Task AddRatingDefinitionAsync(RatingDefinition entity, CancellationToken ct = default)
        {
            _context.RatingDefinitions.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<RatingDefinition>> GetAllRatingDefinitionsAsync(CancellationToken ct = default)
        {            
                return await _context.RatingDefinitions
                    .AsNoTracking()
                    .Where(r => r.IsActive == true)
                    .ToListAsync(ct);
        }

        public async Task<RatingDefinition?> GetRatingDefinitionByIdAsync(short ratingId, CancellationToken ct = default)
        {
            return await _context.RatingDefinitions
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RatingId == ratingId && r.IsActive == true, ct);
        }

        #endregion



        #region GoalKrareview 
        public async Task AddKraReviewAsync(GoalKrareview entity, CancellationToken ct = default)
        {
            _context.GoalKrareviews.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<GoalKrareview?> GetLatestKraReviewAsync(
            int kraId,
            int reviewerId,
            CancellationToken ct = default)
        {
            return await _context.GoalKrareviews
                .Include(r => r.Status)
                .Where(r =>
                    r.Kraid == kraId &&
                    r.ReviewerId == reviewerId &&
                    r.IsActive == true)
                .OrderByDescending(r => r.CreatedAt)
                .FirstOrDefaultAsync(ct);
        }


        public async Task AddGoalKraReviewCommentAsync(GoalKrareviewComment entity, CancellationToken ct = default)
        {
            _context.GoalKrareviewComments.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> IsAllKraReviewedAsync(int goalId, int userId, string evaluationType, CancellationToken ct)
        {
            // Get all KRAs under the goal
            var kras = await _context.GoalKras
                .Where(k => k.GoalId == goalId && k.UserId == userId && k.IsActive == true)
                .Select(k => k.Kraid)
                .ToListAsync(ct);

            foreach (var kraId in kras)
            {
                var lastReview = await _context.GoalKrareviews
                    .Include(r => r.Status)
                    .Where(r =>
                        r.Kraid == kraId &&
                        r.ReviewerId == userId &&
                        r.EvaluationType == evaluationType &&
                        r.IsActive == true)
                    .OrderByDescending(r => r.CreatedAt)
                    .FirstOrDefaultAsync(ct);

                if (lastReview == null)
                    return false;

                if (lastReview.Status?.StatusAction ==
                    TableConstants.RejectedByManager)
                    return false;
            }

            return true;

        }

        public async Task AddGoalKraOverallCommentAsync(GoalKraoverallComment entity, CancellationToken ct)
        {
            await _context.GoalKraoverallComments.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<QuarterlyGoal?> GetGoalWithCycleAsync(int goalId, int userId, CancellationToken ct)
        {
            return await _context.QuarterlyGoals
                .Include(g => g.QidNavigation)
                .ThenInclude(q => q.Cycle)
                .Where(g =>
                    g.GoalId == goalId &&
                    g.IsActive == true &&
                    g.QidNavigation.Cycle.UserAppraisalCycles
                        .Any(uc => uc.UserId == userId && uc.IsActive == true))
                .FirstOrDefaultAsync(ct);
        }


        public async Task<QuarterlyGoal?> GetGoalByIdAsync(int goalId, CancellationToken ct = default)
        {
            return await _context.QuarterlyGoals
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.GoalId == goalId && g.IsActive == true, ct);
        }

        public async Task<(QuarterlyReview? Review,
                           int GoalId,
                           List<GoalKrareview> Reviews,
                           WorkforceSignOffComment? SignOff,
                           List<GoalKraoverallComment> OverallComments,
                           QuarterlyReviewOutcome? outCome)>
        GetGoalReviewSummaryAsync(
            int quarterlyReviewId,
            int userId,
            long? reviewId = null,
            CancellationToken ct = default)
        {
            var review = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .FirstOrDefaultAsync(r =>
                r.ReviewId == quarterlyReviewId &&
                r.IsActive == true,
                ct);

            if (review == null)
                return (null, 0, new(), null, new(), null);

            int cycleId = review.QidNavigation.CycleId!.Value;

            bool userBelongsToCycle = await _context.UserAppraisalCycles
                .AsNoTracking()
                .AnyAsync(uc =>
                    uc.UserId == userId &&
                    uc.CycleId == cycleId &&
                    uc.IsActive == true,
                    ct);

            if (!userBelongsToCycle)
                throw new InvalidOperationException(
                    "User does not belong to this appraisal cycle.");

            int goalId = await _context.QuarterlyGoals
                .AsNoTracking()
                .Where(g =>
                    g.Qid == review.Qid &&
                    g.IsActive == true &&
                    g.YearRange == review.YearRange)
                .Select(g => g.GoalId)
                .FirstOrDefaultAsync(ct);

            bool hasSelfReview = await _context.GoalKrareviews
                .AsNoTracking()
                .AnyAsync(r =>
                    r.QuarterlyReviewId == quarterlyReviewId &&
                    r.Kra.UserId == userId &&
                    r.ReviewerId == userId &&
                    r.EvaluationType == TableConstants.Workforce &&
                    r.IsActive == true,
                    ct);

            if (!hasSelfReview)
            {
                if (goalId == 0)
                    return (review, 0, new(), null, new(), null);

                var emptyReviews = await _context.GoalKras
                    .AsNoTracking()
                    .Where(k =>
                        k.GoalId == goalId &&
                        k.UserId == userId &&
                        k.IsActive == true)
                    .OrderBy(k => k.CreatedAt)
                    .Select(k => new GoalKrareview
                    {
                        ReviewId = 0,
                        QuarterlyReviewId = quarterlyReviewId,
                        Kraid = k.Kraid,
                        Kra = new GoalKra
                        {
                            Kraid = k.Kraid,
                            KraTitle = k.KraTitle,
                            WeightagePercent = k.WeightagePercent,
                            KpiDescription = k.KpiDescription,
                            StartDate = k.StartDate,
                            EndDate = k.EndDate,
                            MeasurementCriteria = k.MeasurementCriteria,
                            Remarks = k.Remarks
                        },
                        EvaluationType = TableConstants.Workforce,
                        RatingId = 0,
                        SummaryComment = null,
                        Status = null,
                        GoalKrareviewComments = new List<GoalKrareviewComment>()
                    })
                    .ToListAsync(ct);

                return (review, goalId, emptyReviews, null, new(), null);
            }

            var reviews = await _context.GoalKrareviews
                .AsNoTracking()
                .Include(r => r.Kra)
                .Include(r => r.Status)
                .Include(r => r.Rating)
                .Include(r => r.GoalKrareviewComments)
                    .ThenInclude(c => c.User)
                .Where(r =>
                    r.QuarterlyReviewId == quarterlyReviewId &&
                    r.IsActive == true &&
                    r.Kra.UserId == userId &&
                    (
                        // Employee self review
                        (r.ReviewerId == userId &&
                         r.EvaluationType == TableConstants.Workforce)

                        // Manager review
                        || r.EvaluationType == TableConstants.ReportingManager
                    ))
                .OrderBy(r => r.Kra.CreatedAt)
                .ToListAsync(ct);

            var overallComments = await _context.GoalKraoverallComments
                .AsNoTracking()
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c =>
                    c.QuarterlyReviewId == quarterlyReviewId &&
                    c.RevieweeId == userId &&
                    c.IsActive == true)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync(ct);

            var signOff = await _context.WorkforceSignOffComments
                .AsNoTracking()
                .Include(s => s.User)
                .FirstOrDefaultAsync(s =>
                    s.QuarterlyReviewId == quarterlyReviewId &&
                    s.UserId == userId &&
                    s.IsActive == true,
                    ct);

            var outcome = await _context.QuarterlyReviewOutcomes
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.QuarterlyReviewId == quarterlyReviewId &&
                    o.UserId == userId &&
                    o.IsActive == true,
                    ct);

            return (review, goalId, reviews, signOff, overallComments, outcome);
        }


        // Employee listing for reviews

        public async Task<(QuarterlyReview Review,
                   List<User> Employees,
                   List<GoalKrareview> Reviews,
                   List<QuarterlyReviewOutcome> Outcomes,
                   string CompanyName,
                   Guid CompanyId,
                   int TotalCount)>
            GetManagerEmployeesForReviewAsync(
            int managerId,
            int quarterlyReviewId,
            int? userId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            var manager = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.UserId == managerId && u.IsActive == true, ct);

            if (manager == null)
                return (null!, new(), new(), new(), string.Empty, Guid.Empty, 0);

            var review = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .FirstAsync(r => r.ReviewId == quarterlyReviewId && r.IsActive == true, ct);

            var cycleId = review.QidNavigation.CycleId;


            var employeesQuery =
                from u in _context.Users.AsNoTracking()
                join uc in _context.UserAppraisalCycles.AsNoTracking()
                on u.UserId equals uc.UserId
                where
                u.ReportingTo == managerId &&
                u.CompanyId == manager.CompanyId &&
                u.IsActive == true &&
                uc.IsActive == true &&
                uc.CycleId == cycleId
                select u;

            employeesQuery = employeesQuery
                .Include(u => u.Department)
                .Include(u => u.Designation);


            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                employeesQuery = employeesQuery.Where(u =>
                    u.UserName.ToLower().Contains(s) ||
                    (u.Department != null && u.Department.DepartmentName.ToLower().Contains(s)) ||
                    (u.Designation != null && u.Designation.DesignationName.ToLower().Contains(s)) ||
                    (u.Email != null && u.Email.ToLower().Contains(s)) ||
                    (u.EmployeeCode != null && u.EmployeeCode.ToLower().Contains(s)));
            }

            int totalCount = await employeesQuery.CountAsync(ct);

            List<User> employees = userId.HasValue && userId.Value > 0
                ? await employeesQuery.Where(u => u.UserId == userId).ToListAsync(ct)
                : await employeesQuery
                    .OrderBy(u => u.UserName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(ct);

            var employeeIds = employees.Select(e => e.UserId).ToList();

            var reviews = await _context.GoalKrareviews
                .AsNoTracking()
                .Include(r => r.Status)
                .Include(r => r.Kra)
                .Where(r =>
                    r.QuarterlyReviewId == quarterlyReviewId &&
                    employeeIds.Contains(r.Kra.UserId) &&
                    r.IsActive == true)
                .ToListAsync(ct);

            var outcomes = await _context.QuarterlyReviewOutcomes
                .AsNoTracking()
                .Where(o =>
                    o.QuarterlyReviewId == quarterlyReviewId &&
                    employeeIds.Contains(o.UserId) &&
                    o.IsActive == true)
                .ToListAsync(ct);

            return (review, employees, reviews, outcomes,
                    manager.Company!.Name, manager.CompanyId, totalCount);
        }


        // Employee reviews in detail

        public async Task<(QuarterlyReview Review,
                   User Employee,
                   List<GoalKrareview> Reviews,
                   List<GoalKraoverallComment> OverallComments,
                   WorkforceSignOffComment? SignOff,
                   QuarterlyReviewOutcome? Outcome,
                   string CompanyName,
                   Guid CompanyId)>
            GetEmployeeReviewDetailAsync(
            int managerId,
            int quarterlyReviewId,
            int userId,
            CancellationToken ct)
        {
            var manager = await _context.Users
                .Include(u => u.Company)
                .FirstAsync(u => u.UserId == managerId && u.IsActive == true, ct);

            var review = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .FirstAsync(r => r.ReviewId == quarterlyReviewId && r.IsActive == true, ct);

            var cycleId = review.QidNavigation.CycleId;


            var employee = await (
                from u in _context.Users
                .Include(u => u.Department)
                .Include(u => u.Designation)
                join uc in _context.UserAppraisalCycles
                on u.UserId equals uc.UserId
                where
                u.UserId == userId &&
                u.ReportingTo == managerId &&
                u.IsActive == true &&
                uc.IsActive == true &&
                uc.CycleId == cycleId
                select u
                ).FirstOrDefaultAsync(ct);

            if (employee == null)
            {
                throw new InvalidOperationException(
                    "Employee does not belong to the appraisal cycle of this quarterly review."
                );
            }


            var reviews = await _context.GoalKrareviews
                .AsNoTracking()
                .Include(r => r.Kra)
                .Include(r => r.Rating)
                .Include(r => r.Status)
                .Include(r => r.GoalKrareviewComments).ThenInclude(c => c.User)
                .Where(r =>
                    r.QuarterlyReviewId == quarterlyReviewId &&
                    r.Kra.UserId == userId &&
                    r.IsActive == true)
                .OrderBy(r => r.Kra.CreatedAt)
                .ToListAsync(ct);

            var overallComments = await _context.GoalKraoverallComments
                .AsNoTracking()
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c =>
                    c.QuarterlyReviewId == quarterlyReviewId &&
                    c.RevieweeId == userId &&
                    c.IsActive == true)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync(ct);

            var signOff = await _context.WorkforceSignOffComments
                .AsNoTracking()
                .Include(s => s.User)
                .FirstOrDefaultAsync(s =>
                    s.QuarterlyReviewId == quarterlyReviewId &&
                    s.UserId == userId &&
                    s.IsActive == true, ct);

            var outcome = await _context.QuarterlyReviewOutcomes
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.QuarterlyReviewId == quarterlyReviewId &&
                    o.UserId == userId &&
                    o.IsActive == true, ct);

            return (review, employee, reviews, overallComments, signOff, outcome,
                    manager.Company!.Name, manager.CompanyId);
        }


        public async Task<List<GoalKrareview>> GetGoalKraReviewsByQuarterAndUserAsync(int quarterlyReviewId, int employeeUserId, int managerUserId, CancellationToken ct)
        {
            return await _context.GoalKrareviews
                .Include(r => r.Kra)
                .Include(r => r.Status)
                .Include(r => r.Rating)
                .Include(r => r.GoalKrareviewComments)
                .Where(r => r.QuarterlyReviewId == quarterlyReviewId
                 && r.IsActive == true
                 && (r.ReviewerId == employeeUserId || r.ReviewerId == managerUserId))
                .ToListAsync(ct);
        }

        public async Task<List<GoalKrareview>> GetManagerReviewsAsync(int quarterlyReviewId, int employeeUserId, CancellationToken ct)
        {
            return await _context.GoalKrareviews
                .Where(r =>
                r.QuarterlyReviewId == quarterlyReviewId &&
                r.IsActive == true &&
                r.EvaluationType == TableConstants.ReportingManager &&                
                r.Kra.UserId == employeeUserId && 
                r.Status.StatusAction != TableConstants.DisputedByEmployee)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<List<GoalKrareview>> GetAllReviewsForQuarterAndEmployeeAsync(int quarterlyReviewId, int employeeUserId, CancellationToken ct)
        {
            return await _context.GoalKrareviews
                .Where(r =>
                r.QuarterlyReviewId == quarterlyReviewId &&
                r.IsActive == true &&
                r.Kra.UserId == employeeUserId)
                .ToListAsync(ct);
        }
        public async Task UpdateGoalKraReviewsBulkAsync(List<GoalKrareview> reviews, CancellationToken ct)
        {
            _context.GoalKrareviews.UpdateRange(reviews);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> HasPendingOverallCommentForQuarterlyReviewAsync(int quarterlyReviewId, int userId, CancellationToken ct)
        {
            var pendingStatusId = await _context.Statuses
                .Where(s => s.StatusAction == TableConstants.PendingWithManager)
                .Select(s => s.StatusId)
                .FirstAsync(ct);

            return await _context.GoalKraoverallComments
                .AnyAsync(c =>
                    c.QuarterlyReviewId == quarterlyReviewId &&
                    c.RevieweeId == userId &&
                    c.StatusId == pendingStatusId &&
                    c.IsActive == true,
                    ct);
        }

        public async Task<bool> HasEmployeeSubmittedSignOffCommentForQuarterlyReview(int quarterlyReviewId, int userId, CancellationToken ct)
        {
            return await _context.WorkforceSignOffComments.AnyAsync(x => x.QuarterlyReviewId == quarterlyReviewId 
                        && x.UserId == userId
                        && x.IsActive == true && !string.IsNullOrEmpty(x.CommentText), ct);
        }


        #region Manager review kra and comment

        public async Task<GoalKrareview?> GetEmployeeKraReviewAsync(int kraId, int quarterlyReviewId, int employeeId, CancellationToken ct = default)
        {
            return await _context.GoalKrareviews
                .AsNoTracking()
                .Include(r => r.Kra) 
                .FirstOrDefaultAsync(r =>
                r.Kraid == kraId &&
                r.QuarterlyReviewId == quarterlyReviewId &&
                r.Kra.UserId == employeeId &&   
                r.IsActive == true,
                ct);
        }

        public async Task<GoalKraoverallComment?> GetEmployeeOverallCommentAsync(int quarterlyReviewId, int employeeId, CancellationToken ct = default)
        {
            return await _context.GoalKraoverallComments
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.QuarterlyReviewId == quarterlyReviewId &&
                    c.UserId == employeeId &&
                    c.IsActive == true, ct);
        }



        public async Task AddManagerKraAndOverallReplyAsync(
            List<GoalKrareview> managerKraReviews,
            List<GoalKrareviewComment> managerKraComments,
            GoalKraoverallComment? managerOverallReply,
            QuarterlyReviewPotentialInput? potentialInput,
            QuarterlyReviewOutcome? outcome,
            CancellationToken ct = default)
        {
            using var tx = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                if (managerKraReviews.Any())
                    await _context.GoalKrareviews.AddRangeAsync(managerKraReviews, ct);

                if (managerKraComments.Any())
                    await _context.GoalKrareviewComments.AddRangeAsync(managerKraComments, ct);

                if (managerOverallReply != null)
                    await _context.GoalKraoverallComments.AddAsync(managerOverallReply, ct);

                if (potentialInput != null)
                    await _context.QuarterlyReviewPotentialInputs.AddAsync(potentialInput, ct);

                if (outcome != null)
                    await _context.QuarterlyReviewOutcomes.AddAsync(outcome, ct);

                await _context.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        #endregion

        #endregion

        #region nineboxGet
        public async Task<NineBoxMatrixMaster?> GetNineBoxCategoryAsync(short performanceLevel, short potentialLevel, CancellationToken ct = default)
        {
            return await _context.NineBoxMatrixMasters.Where(n => n.PerformanceLevel == performanceLevel &&
            n.PotentialLevel == potentialLevel && n.IsActive == true).FirstOrDefaultAsync(ct);
        }
        #endregion    

        public async Task<QuarterlyReviewOutcome?> GetActiveOutcomeAsync(int quarterlyReviewId, int userId, CancellationToken ct)
        {
            return await _context.QuarterlyReviewOutcomes
                .FirstOrDefaultAsync(x =>
                x.QuarterlyReviewId == quarterlyReviewId &&
                x.UserId == userId && 
                x.IsActive == true, ct);
        }

        public async Task<QuarterlyReviewPotentialInput?> GetActivePotentialAsync(int quarterlyReviewId, int userId, CancellationToken ct)
        {
            return await _context.QuarterlyReviewPotentialInputs
                .FirstOrDefaultAsync(x =>
                x.QuarterlyReviewId == quarterlyReviewId &&
                x.UserId == userId &&
                x.IsActive == true, ct);
        }

        public async Task<List<GoalKrareview>> GetLatestManagerReviewsAsync(
    int quarterlyReviewId,
    int employeeId,
    int managerId,
    CancellationToken ct)
        {
            return await _context.GoalKrareviews
                .Include(r => r.Status)
                .Include(r => r.Kra)
                .Where(r =>
                r.QuarterlyReviewId == quarterlyReviewId &&
                r.EvaluationType == TableConstants.ReportingManager &&
                r.ReviewerId == managerId &&
                r.Kra.UserId == employeeId &&
                r.IsActive == true)
                .GroupBy(r => r.Kraid)
                .Select(g => g
                .OrderByDescending(r => r.ReviewId)
                .First())
                .ToListAsync(ct);
        }

        public async Task<decimal> GetTotalWeightageAsync(
        int quarterlyReviewId,
        int employeeId,
        CancellationToken ct)
        {
            return await _context.GoalKrareviews
        .Where(r =>
            r.QuarterlyReviewId == quarterlyReviewId &&
            r.Kra.UserId == employeeId &&
            r.IsActive == true)
        .GroupBy(r => r.Kraid)
        .Select(g => g.First().Kra.WeightagePercent)
        .SumAsync(ct);
        }

        public async Task<decimal?> GetScoreAsync(
        int quarterlyReviewId,
        int employeeId,
        string evaluationType,
        CancellationToken ct)
        {
            var query = _context.GoalKrareviews
                .Where(r =>
                r.QuarterlyReviewId == quarterlyReviewId &&
                r.Kra.UserId == employeeId &&
                r.EvaluationType == evaluationType &&
                r.IsActive == true);

            if (evaluationType == TableConstants.ReportingManager)
            {
                query = query.Where(r =>
                    r.Status != null &&
                    r.Status.StatusAction != TableConstants.DisputedByEmployee);
            }

            var score = await query.SumAsync(r =>
                (decimal?)(r.Rating.Score * r.Kra.WeightagePercent / 100m)
            , ct);

            return score.HasValue ? Math.Round(score.Value, 2, MidpointRounding.AwayFromZero) : null;
        }

        public async Task<RatingDefinition?> GetRatingDefinitionByScoreAsync(
            decimal score,
            CancellationToken ct)
        {
            return await _context.RatingDefinitions
                .Where(r => r.IsActive == true && score >= r.Score)
                .OrderByDescending(r => r.Score)
                .FirstOrDefaultAsync(ct);
        }


        public async Task<List<GoalKraoverallComment>>GetManagerOverallCommentsAsync(
            int quarterlyReviewId,
            int employeeId,
            CancellationToken ct)
        {
            return await _context.GoalKraoverallComments
                .Where(c =>
                    c.QuarterlyReviewId == quarterlyReviewId &&
                    c.RevieweeId == employeeId &&
                    c.UserId != employeeId &&
                    c.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task<List<GoalKraoverallComment>>GetOverallCommentsByQuarterAndUserAsync(
            int quarterlyReviewId,
            int employeeId,
            CancellationToken ct)
        {
            return await _context.GoalKraoverallComments
                .Where(c =>
                    c.QuarterlyReviewId == quarterlyReviewId &&
                    c.RevieweeId == employeeId &&
                    c.IsActive == true)
                .ToListAsync(ct);
        }


        public async Task UpdateGoalKraOverallCommentsBulkAsync(
            List<GoalKraoverallComment> comments,
            CancellationToken ct)
        {
            _context.GoalKraoverallComments.UpdateRange(comments);
            await _context.SaveChangesAsync(ct);
        }

        #region Quarterly Structure Creation

        public async Task<AppraisalCycleMaster?> GetCycleWithQuartersAsync(
            int cycleId,
            CancellationToken ct)
        {
            return await _context.AppraisalCycleMasters
                .AsNoTracking()
                .Include(c => c.QuarterMasters)
                .FirstOrDefaultAsync(c =>
                    c.CycleId == cycleId &&
                    c.IsActive == true,
                    ct);
        }

        public async Task<bool> HasAnyQuarterlyDataAsync(
            List<int> qids,
            CancellationToken ct)
        {
            bool goalsExist = await _context.QuarterlyGoals
                .AsNoTracking()
                .AnyAsync(g => qids.Contains(g.Qid) && g.IsActive == true, ct);

            if (goalsExist)
                return true;

            bool reviewsExist = await _context.QuarterlyReviews
                .AsNoTracking()
                .AnyAsync(r => qids.Contains(r.Qid) && r.IsActive == true, ct);

            return reviewsExist;
        }

        public async Task AddQuarterlyGoalsBulkAsync(
            List<QuarterlyGoal> goals,
            CancellationToken ct)
        {
            await _context.QuarterlyGoals.AddRangeAsync(goals, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task AddQuarterlyReviewsBulkAsync(
            List<QuarterlyReview> reviews,
            CancellationToken ct)
        {
            await _context.QuarterlyReviews.AddRangeAsync(reviews, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<(List<AppraisalCycleMaster> Cycles, int TotalCount)> GetCyclesWithQuarterDataAsync(
            Guid companyId,
            int? cycleId,
            string? search,
            int pageNo,
            int pageSize,
            CancellationToken ct)
        {
            var query = _context.AppraisalCycleMasters
                .AsNoTracking()
                .Include(c => c.QuarterMasters)
                    .ThenInclude(q => q.QuarterlyGoals)
                .Include(c => c.QuarterMasters)
                    .ThenInclude(q => q.QuarterlyReviews)
                .Where(c => c.CompanyId == companyId && c.IsActive == true);

            // Filter by cycleId if provided
            if (cycleId.HasValue)
                query = query.Where(c => c.CycleId == cycleId.Value);

            // Search by CycleName if provided
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.CycleName.Contains(search));

            // Get total count before pagination
            int totalCount = await query.CountAsync(ct);

            // Apply pagination
            var cycles = await query
                .OrderByDescending(c => c.CycleStartDate)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (cycles, totalCount);
        }

        #endregion


        #region HR dashboard with FY filter + pagination
        public async Task<(List<AppraisalCycleMaster> Cycles,
                           List<QuarterMaster> Quarters,
                           IEnumerable<QuarterlyGoal> Goals,
                           IEnumerable<QuarterlyReview> Reviews,
                           string CompanyName,
                           int TotalCount)>
            GetHrDashboardAsync(
                Guid companyId,
                string? fy,
                int page,
                int pageSize,
                CancellationToken ct = default)
        {
            var company = await _context.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CompanyId == companyId, ct);

            if (company == null)
                return (new(), new(), Enumerable.Empty<QuarterlyGoal>(),
                        Enumerable.Empty<QuarterlyReview>(), string.Empty, 0);

            var query = _context.AppraisalCycleMasters
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && c.IsActive == true);

            // FY filter
            if (!string.IsNullOrWhiteSpace(fy))
            {
                query = query.Where(c => c.CycleName.Contains(fy));
            }
            else
            {
                //  Default: current FY
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                query = query.Where(c =>
                    c.CycleStartDate <= today &&
                    c.CycleEndDate >= today);
            }

            var totalCount = await query.CountAsync(ct);

            var cycles = await query
                .OrderByDescending(c => c.CycleStartDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            if (!cycles.Any())
                return (new(), new(), Enumerable.Empty<QuarterlyGoal>(),
                        Enumerable.Empty<QuarterlyReview>(), company.Name, totalCount);

            var cycleIds = cycles.Select(c => c.CycleId).ToList();

            var quarters = await _context.QuarterMasters
                .AsNoTracking()
                .Where(q => q.IsActive == true && cycleIds.Contains(q.CycleId!.Value))
                .ToListAsync(ct);

            var goals = await _context.QuarterlyGoals
                .AsNoTracking()
                .Include(g => g.QidNavigation)
                .Where(g => g.IsActive == true &&
                    cycleIds.Contains(g.QidNavigation.CycleId!.Value))
                .ToListAsync(ct);

            var reviews = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .Include(r => r.AnnualReviews)
                .Where(r => r.IsActive == true &&
                    cycleIds.Contains(r.QidNavigation.CycleId!.Value))
                .ToListAsync(ct);

            return (cycles, quarters, goals, reviews, company.Name, totalCount);
        }
        #endregion

        public async Task<(QuarterlyGoal Goal,
                   List<User> Employees,
                   List<GoalKra> Kras,
                   string CompanyName,
                   Guid CompanyId,
                   int TotalCount)>
GetHrEmployeesForGoalAsync(
    Guid companyId,
    int goalId,
    int? departmentId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default)
        {
            var goal = await _context.QuarterlyGoals
                .AsNoTracking()
                .Include(g => g.QidNavigation)
                .FirstOrDefaultAsync(g =>
                    g.GoalId == goalId &&
                    g.IsActive == true,
                    ct);

            if (goal == null || goal.QidNavigation?.CycleId == null)
                return (null!, new(), new(), string.Empty, Guid.Empty, 0);

            var cycleId = goal.QidNavigation.CycleId.Value;

            var employeesQuery =
                from u in _context.Users
                    .AsNoTracking()
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                join uc in _context.UserAppraisalCycles.AsNoTracking()
                    on u.UserId equals uc.UserId
                where
                    u.CompanyId == companyId &&
                    u.IsActive == true &&
                    uc.IsActive == true &&
                    uc.CycleId == cycleId
                select u;

            // Department filter
            if (departmentId.HasValue && departmentId > 0)
                employeesQuery = employeesQuery
                    .Where(u => u.DepartmentId == departmentId);

            // Search (case-insensitive)
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                employeesQuery = employeesQuery.Where(u =>
                    u.UserName.ToLower().Contains(s) ||
                    (u.Email != null && u.Email.ToLower().Contains(s)) ||
                    (u.EmployeeCode != null && u.EmployeeCode.ToLower().Contains(s)) ||
                    (u.Department != null &&
                        u.Department.DepartmentName.ToLower().Contains(s)));
            }

            var totalCount = await employeesQuery.CountAsync(ct);

            var employees = userId.HasValue && userId > 0
                ? await employeesQuery.Where(u => u.UserId == userId).ToListAsync(ct)
                : await employeesQuery
                    .OrderBy(u => u.UserName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(ct);

            var employeeIds = employees.Select(e => e.UserId).ToList();

            var kras = await _context.GoalKras
                .AsNoTracking()
                .Include(k => k.Status)
                .Where(k =>
                    k.GoalId == goalId &&
                    k.IsActive == true &&
                    employeeIds.Contains(k.UserId))
                .ToListAsync(ct);

            var company = await _context.Companies
                .Where(c => c.CompanyId == companyId)
                .Select(c => new { c.CompanyId, c.Name })
                .FirstAsync(ct);

            return (goal, employees, kras, company.Name, company.CompanyId, totalCount);
        }


        public async Task<(QuarterlyReview Review,
                   List<User> Employees,
                   List<GoalKrareview> Reviews,
                   List<QuarterlyReviewOutcome> Outcomes,
                   List<HRMS_Domain.Models.Entity.AnnualReview> AnnualReviews,
                   string CompanyName,
                   int TotalCount)>
            GetHrEmployeesForReviewAsync(
            Guid companyId,
            int quarterlyReviewId,
            int? departmentId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            var review = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .FirstOrDefaultAsync(r =>
                    r.ReviewId == quarterlyReviewId &&
                    r.IsActive == true, ct);

            if (review == null)
                return (null!, new(), new(), new(), new(), string.Empty, 0);

            var cycleId = review.QidNavigation.CycleId;

            var employeesQuery =
                from u in _context.Users.AsNoTracking()
                join uc in _context.UserAppraisalCycles.AsNoTracking()
                    on u.UserId equals uc.UserId
                where
                    u.CompanyId == companyId &&
                    u.IsActive == true &&
                    uc.IsActive == true &&
                    uc.CycleId == cycleId
                select u;

            employeesQuery = employeesQuery
                .Include(u => u.Department)
                .Include(u => u.Designation);

            //  Department filter
            if (departmentId.HasValue && departmentId > 0)
            {
                employeesQuery = employeesQuery
                    .Where(u => u.DepartmentId == departmentId);
            }

            //  Search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                employeesQuery = employeesQuery.Where(u =>
                    u.UserName.ToLower().Contains(s) ||
                    (u.Email != null && u.Email.ToLower().Contains(s)) ||
                    (u.EmployeeCode != null && u.EmployeeCode.ToLower().Contains(s)) ||
                    (u.Department != null && u.Department.DepartmentName.ToLower().Contains(s)));
            }

            var totalCount = await employeesQuery.CountAsync(ct);

            var employees = await employeesQuery
                .OrderBy(u => u.UserName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var employeeIds = employees.Select(e => e.UserId).ToList();

            var reviews = await _context.GoalKrareviews
                .AsNoTracking()
                .Include(r => r.Status)
                .Include(r => r.Kra)
                .Where(r =>
                    r.QuarterlyReviewId == quarterlyReviewId &&
                    employeeIds.Contains(r.Kra.UserId) &&
                    r.IsActive == true)
                .ToListAsync(ct);

            var outcomes = await _context.QuarterlyReviewOutcomes
                .AsNoTracking()
                .Where(o =>
                    o.QuarterlyReviewId == quarterlyReviewId &&
                    employeeIds.Contains(o.UserId) &&
                    o.IsActive == true)
                .ToListAsync(ct);

            var annualReviews = await _context.AnnualReviews.AsNoTracking().Include(ar => ar.Status)
                .Where(ar =>
                ar.QuarterlyReviewId == quarterlyReviewId &&
                employeeIds.Contains(ar.EmployeeId) &&
                ar.IsActive == true)
                .ToListAsync(ct);

            var companyName = await _context.Companies
                .Where(c => c.CompanyId == companyId)
                .Select(c => c.Name)
                .FirstAsync(ct);

            return (review, employees, reviews, outcomes, annualReviews, companyName, totalCount);
        }

        public async Task<(QuarterlyGoal Goal,
                   User Employee,
                   List<GoalKra> Kras,
                   string CompanyName,
                   Guid CompanyId)>
GetHrEmployeeGoalDetailAsync(
    Guid companyId,
    int goalId,
    int userId,
    CancellationToken ct)
        {
            var goal = await _context.QuarterlyGoals
                .Include(g => g.QidNavigation)
                .FirstOrDefaultAsync(g =>
                    g.GoalId == goalId &&
                    g.IsActive == true,
                    ct);

            if (goal == null || goal.QidNavigation?.CycleId == null)
                throw new InvalidOperationException("Invalid goal or cycle.");

            var cycleId = goal.QidNavigation.CycleId.Value;

            var employee = await (
                from u in _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                join uc in _context.UserAppraisalCycles
                    on u.UserId equals uc.UserId
                where
                    u.UserId == userId &&
                    u.CompanyId == companyId &&
                    u.IsActive == true &&
                    uc.IsActive == true &&
                    uc.CycleId == cycleId
                select u
            ).FirstOrDefaultAsync(ct);

            if (employee == null)
                throw new UnauthorizedAccessException(
                    "Employee does not belong to this appraisal cycle.");

            var kras = await _context.GoalKras
                .Include(k => k.Status)
                .Include(k => k.CreatedByNavigation)
                .Include(k => k.EditedByNavigation)
                .Where(k =>
                    k.GoalId == goalId &&
                    k.UserId == userId &&
                    k.IsActive == true)
                .OrderBy(k => k.CreatedAt)
                .ToListAsync(ct);

            var company = await _context.Companies
                .Where(c => c.CompanyId == companyId)
                .Select(c => new { c.CompanyId, c.Name })
                .FirstAsync(ct);

            return (goal, employee, kras, company.Name, company.CompanyId);
        }


        public async Task<(QuarterlyReview Review,
                   User Employee,
                   List<GoalKrareview> Reviews,
                   List<GoalKraoverallComment> OverallComments,
                   WorkforceSignOffComment? SignOff,
                   QuarterlyReviewOutcome? Outcome,
                   string CompanyName,
                   Guid CompanyId)>
GetHrEmployeeQuarterlyReviewDetailAsync(
    Guid companyId,
    int quarterlyReviewId,
    int userId,
    CancellationToken ct)
        {
            var review = await _context.QuarterlyReviews
                .Include(r => r.QidNavigation)
                .FirstAsync(r => r.ReviewId == quarterlyReviewId && r.IsActive == true, ct);

            var cycleId = review.QidNavigation.CycleId;

            var employee = await (
                from u in _context.Users
                    .Include(u => u.Department)
                    .Include(u => u.Designation)
                join uc in _context.UserAppraisalCycles
                    on u.UserId equals uc.UserId
                where
                    u.UserId == userId &&
                    u.CompanyId == companyId &&
                    u.IsActive == true &&
                    uc.IsActive == true &&
                    uc.CycleId == cycleId
                select u
            ).FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Employee not in this cycle.");

            var reviews = await _context.GoalKrareviews
                .Include(r => r.Kra)
                .Include(r => r.Rating)
                .Include(r => r.Status)
                .Include(r => r.GoalKrareviewComments).ThenInclude(c => c.User)
                .Where(r =>
                    r.QuarterlyReviewId == quarterlyReviewId &&
                    r.Kra.UserId == userId &&
                    r.IsActive == true)
                .OrderBy(r => r.Kra.CreatedAt)
                .ToListAsync(ct);

            var overallComments = await _context.GoalKraoverallComments
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c =>
                    c.QuarterlyReviewId == quarterlyReviewId &&
                    c.RevieweeId == userId &&
                    c.IsActive == true)
                .ToListAsync(ct);

            var signOff = await _context.WorkforceSignOffComments
                .FirstOrDefaultAsync(s =>
                    s.QuarterlyReviewId == quarterlyReviewId &&
                    s.UserId == userId &&
                    s.IsActive == true, ct);

            var outcome = await _context.QuarterlyReviewOutcomes
                .FirstOrDefaultAsync(o =>
                    o.QuarterlyReviewId == quarterlyReviewId &&
                    o.UserId == userId &&
                    o.IsActive == true, ct);

            var company = await _context.Companies
                .Where(c => c.CompanyId == companyId)
                .Select(c => new { c.CompanyId, c.Name })
                .FirstAsync(ct);

            return (review, employee, reviews, overallComments, signOff, outcome,
                    company.Name, company.CompanyId);
        }


        public async Task<HRMS_Domain.Models.Entity.AnnualReview?>
            GetAnnualReviewForHrAsync(
            int annualReviewId,
            int userId,
            Guid companyId,
            CancellationToken ct)
        {
            return await _context.AnnualReviews
                .Include(a => a.Employee)
                .Include(a => a.Manager)
                .Include(a => a.Status)
                .FirstOrDefaultAsync(a =>
                    a.AnnualReviewId == annualReviewId &&
                    a.EmployeeId == userId &&
                    a.Employee.CompanyId == companyId &&
                    a.IsActive == true,
                    ct);
        }


        public async Task UpdateAnnualReviewAsync(HRMS_Domain.Models.Entity.AnnualReview review, CancellationToken ct)
        {
            _context.AnnualReviews.Update(review);
            await _context.SaveChangesAsync(ct);
        }



    }
}
