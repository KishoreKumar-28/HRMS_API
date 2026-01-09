using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        public async Task<(IEnumerable<QuarterlyGoal> Goals,
                   IEnumerable<QuarterlyReview> Reviews,
                   IEnumerable<GoalKra> Kras,
                   string CompanyName,
                   List<QuarterMaster> Quarters,
                   DateTime FiscalYearStart,
                   DateTime FiscalYearEnd)>
    GetCurrentYearGoalsAndReviewsAsync(int userId, CancellationToken cancellationToken = default)
        {
            var today = DateTime.UtcNow;

            // Get user and company
            var user = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

            if (user == null || user.CompanyId == Guid.Empty)
                return (Enumerable.Empty<QuarterlyGoal>(), Enumerable.Empty<QuarterlyReview>(),
                        Enumerable.Empty<GoalKra>(), string.Empty, new List<QuarterMaster>(),
                        DateTime.MinValue, DateTime.MinValue);

            var companyId = user.CompanyId;
            var companyName = user.Company?.Name ?? string.Empty;

            // Get company’s quarters
            var quarters = await _context.QuarterMasters
                .AsNoTracking()
                .Where(q => q.CompanyId == companyId && q.IsActive == true)
                .OrderBy(q => q.Qid)
                .ToListAsync(cancellationToken);

            if (!quarters.Any())
                throw new InvalidOperationException($"No QuarterMaster setup found for {companyName}.");

            // Determine fiscal start/end based on Q1/Q4
            var q1 = quarters.First();
            var q4 = quarters.Last();

            int startMonth = DateTime.ParseExact(q1.FromMonth, "MMM", null).Month;
            int endMonth = DateTime.ParseExact(q4.EndMonth, "MMM", null).Month;
            int currentYear = today.Year;

            DateTime fiscalStart;
            DateTime fiscalEnd;

            if (startMonth <= endMonth)
            {
                // Jan–Dec fiscal
                fiscalStart = DateTime.SpecifyKind(new DateTime(currentYear, startMonth, 1), DateTimeKind.Utc);
                fiscalEnd = DateTime.SpecifyKind(
                    new DateTime(currentYear, endMonth, DateTime.DaysInMonth(currentYear, endMonth)),
                    DateTimeKind.Utc);
            }
            else
            {
                // Cross-year (e.g., Jul–Jun)
                if (today.Month >= startMonth)
                {
                    fiscalStart = DateTime.SpecifyKind(new DateTime(currentYear, startMonth, 1), DateTimeKind.Utc);
                    fiscalEnd = DateTime.SpecifyKind(
                        new DateTime(currentYear + 1, endMonth, DateTime.DaysInMonth(currentYear + 1, endMonth)),
                        DateTimeKind.Utc);
                }
                else
                {
                    fiscalStart = DateTime.SpecifyKind(new DateTime(currentYear - 1, startMonth, 1), DateTimeKind.Utc);
                    fiscalEnd = DateTime.SpecifyKind(
                        new DateTime(currentYear, endMonth, DateTime.DaysInMonth(currentYear, endMonth)),
                        DateTimeKind.Utc);
                }
            }

            // Filter strictly by fiscal year (no next cycle)
            int fiscalStartYear = fiscalStart.Year;
            int fiscalEndYear = fiscalEnd.Year;

            var goals = await _context.QuarterlyGoals
                .AsNoTracking()
                .Include(g => g.QidNavigation)
                .Where(g => g.IsActive == true &&
                            g.QidNavigation.CompanyId == companyId &&
                            g.CreatedAt.HasValue &&
                            g.CreatedAt.Value >= fiscalStart &&
                            g.CreatedAt.Value <= fiscalEnd &&
                            (
                                g.YearRange == fiscalStartYear.ToString() ||
                                g.YearRange == $"{fiscalStartYear}-{fiscalEndYear}" // in case stored as range string
                            ))
                .OrderBy(g => g.Qid)
                .ToListAsync(cancellationToken);

            var reviews = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .Where(r => r.IsActive == true &&
                            r.QidNavigation.CompanyId == companyId &&
                            r.CreatedAt.HasValue &&
                            r.CreatedAt.Value >= fiscalStart &&
                            r.CreatedAt.Value <= fiscalEnd &&
                            (
                                r.YearRange == fiscalStartYear.ToString() ||
                                r.YearRange == $"{fiscalStartYear}-{fiscalEndYear}"
                            ))
                .OrderBy(r => r.Qid)
                .ToListAsync(cancellationToken);

            var goalIds = goals.Select(g => g.GoalId).ToList();

            var kras = await _context.GoalKras
                .Include(k => k.Status)
                .Include(k => k.CreatedByNavigation)
                .Include(k => k.EditedByNavigation)
                .Where(k => k.UserId == userId && k.IsActive == true && goalIds.Contains(k.GoalId))
                .ToListAsync(cancellationToken);

            return (goals, reviews, kras, companyName, quarters, fiscalStart, fiscalEnd);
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
                .FirstOrDefaultAsync(u => u.UserId == userId, ct);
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
                .FirstAsync(g => g.GoalId == goalId && g.IsActive == true, ct);

            var employeesQuery = _context.Users
                .AsNoTracking()
                .Include(u => u.Department)
                .Include(u => u.Designation)
                .Where(u =>
                    u.ReportingTo == managerId &&
                    u.CompanyId == manager.CompanyId &&
                    u.IsActive == true);

            if (!string.IsNullOrWhiteSpace(search))
            {
                employeesQuery = employeesQuery.Where(u =>
                    u.UserName.Contains(search) ||
                    (u.Department != null && u.Department.DepartmentName.Contains(search)) ||
                    (u.Designation != null && u.Designation.DesignationName.Contains(search)));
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
                .FirstAsync(u => u.UserId == managerId && u.IsActive == true, ct);

            var employee = await _context.Users
                .Include(u => u.Department)
                .Include(u => u.Designation)
                .FirstAsync(u =>
                    u.UserId == userId &&
                    u.ReportingTo == managerId &&
                    u.IsActive == true, ct);

            var goal = await _context.QuarterlyGoals
                .Include(g => g.QidNavigation)
                .FirstAsync(g => g.GoalId == goalId && g.IsActive == true, ct);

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
            return await _context.GoalKras
                .AsNoTracking()
                .Include(k => k.Goal)
                .Where(k => k.GoalId == goalId && k.UserId == userId && k.IsActive == true)
                .ToListAsync(ct);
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
                .FirstOrDefaultAsync(g => g.GoalId == goalId && g.IsActive == true, ct);

            if (goal == null)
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
                (r.Status.StatusAction == TableConstants.Completed || r.Status.StatusAction == TableConstants.PendingHrManager)).AnyAsync(ct);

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

        /// <summary>
        /// Retrieves all quarterly goals, reviews, and quarter master configuration 
        /// for a manager based on their company and the dynamically calculated fiscal year.
        /// </summary>
        /// <param name="managerId">
        /// The user ID of the manager for whom the data is retrieved.
        /// </param>
        /// <param name="cancellationToken">
        /// A token to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        ///   <item>
        ///     <description><see cref="IEnumerable{QuarterlyGoal}"/> - All goals within the fiscal year.</description>
        ///   </item>
        ///   <item>
        ///     <description><see cref="IEnumerable{QuarterlyReview}"/> - All reviews within the fiscal year.</description>
        ///   </item>
        ///   <item>
        ///     <description><see cref="List{QuarterMaster}"/> - Quarter master configuration (Q1–Q4) for the manager's company.</description>
        ///   </item>
        ///   <item>
        ///     <description><see cref="string"/> - The name of the company.</description>
        ///   </item>
        ///   <item>
        ///     <description><see cref="Guid"/> - The unique CompanyId.</description>
        ///   </item>
        ///   <item>
        ///     <description><see cref="DateTime"/> - The calculated fiscal year start date.</description>
        ///   </item>
        ///   <item>
        ///     <description><see cref="DateTime"/> - The calculated fiscal year end date.</description>
        ///   </item>
        /// </list>
        /// If no manager or company is found, an empty result is returned.
        /// If no quarter master configuration exists, an <see cref="InvalidOperationException"/> is thrown.
        /// </returns>
        /// <remarks>
        /// This method:
        /// <list type="number">
        ///   <item>Fetches the manager and their associated company details.</item>
        ///   <item>Retrieves all quarter master records for the company.</item>
        ///   <item>Dynamically calculates fiscal year start and end based on Q1 and Q4 definitions.</item>
        ///   <item>Retrieves goals and reviews that fall within the fiscal year and match the company's configuration.</item>
        /// </list>
        /// The fiscal year supports both same-year and cross-year configurations (e.g., July–June).
        /// </remarks>


        public async Task<(IEnumerable<QuarterlyGoal> Goals,
                   IEnumerable<QuarterlyReview> Reviews,
                   List<QuarterMaster> Quarters,
                   string CompanyName,
                   Guid CompanyId,
                   DateTime FiscalYearStart,
                   DateTime FiscalYearEnd)>
    GetManagerQuarterGoalsAndReviewsAsync(int managerId, CancellationToken cancellationToken = default)
        {
            var today = DateTime.UtcNow;

            // Manager & company
            var manager = await _context.Users
                .Include(u => u.Company)               
                .FirstOrDefaultAsync(u => u.UserId == managerId, cancellationToken);

            if (manager == null || manager.CompanyId == Guid.Empty)
            {
                return (Enumerable.Empty<QuarterlyGoal>(),
                        Enumerable.Empty<QuarterlyReview>(),
                        new List<QuarterMaster>(),
                        string.Empty,
                        Guid.Empty,
                        DateTime.MinValue,
                        DateTime.MinValue);
            }

            var companyId = manager.CompanyId;
            var companyName = manager.Company?.Name ?? string.Empty;

            // Get quarter config for company
            var quarters = await _context.QuarterMasters
                .AsNoTracking()
                .Where(q => q.CompanyId == companyId && q.IsActive == true)
                .OrderBy(q => q.Qid)
                .ToListAsync(cancellationToken);

            if (!quarters.Any())
                throw new InvalidOperationException($"No QuarterMaster setup found for {companyName}.");

            // Compute fiscal year dynamically
            var q1 = quarters.First();
            var q4 = quarters.Last();

            int startMonth = DateTime.ParseExact(q1.FromMonth, "MMM", null).Month;
            int endMonth = DateTime.ParseExact(q4.EndMonth, "MMM", null).Month;
            int currentYear = today.Year;

            DateTime fiscalStart;
            DateTime fiscalEnd;

            if (startMonth <= endMonth)
            {
                fiscalStart = DateTime.SpecifyKind(new DateTime(currentYear, startMonth, 1), DateTimeKind.Utc);
                fiscalEnd = DateTime.SpecifyKind(
                    new DateTime(currentYear, endMonth, DateTime.DaysInMonth(currentYear, endMonth)),
                    DateTimeKind.Utc);
            }
            else
            {
                if (today.Month >= startMonth)
                {
                    fiscalStart = DateTime.SpecifyKind(new DateTime(currentYear, startMonth, 1), DateTimeKind.Utc);
                    fiscalEnd = DateTime.SpecifyKind(
                        new DateTime(currentYear + 1, endMonth, DateTime.DaysInMonth(currentYear + 1, endMonth)),
                        DateTimeKind.Utc);
                }
                else
                {
                    fiscalStart = DateTime.SpecifyKind(new DateTime(currentYear - 1, startMonth, 1), DateTimeKind.Utc);
                    fiscalEnd = DateTime.SpecifyKind(
                        new DateTime(currentYear, endMonth, DateTime.DaysInMonth(currentYear, endMonth)),
                        DateTimeKind.Utc);
                }
            }

            int fiscalStartYear = fiscalStart.Year;
            int fiscalEndYear = fiscalEnd.Year;

            // Get Goals for current fiscal (no next year)
            var goals = await _context.QuarterlyGoals
                .AsNoTracking()
                .Include(g => g.QidNavigation)
                .Where(g => g.IsActive == true &&
                            g.QidNavigation.CompanyId == companyId &&
                            g.CreatedAt >= fiscalStart &&
                            g.CreatedAt <= fiscalEnd &&
                            (
                                g.YearRange == fiscalStartYear.ToString() ||
                                g.YearRange == $"{fiscalStartYear}-{fiscalEndYear}"
                            ))
                .OrderBy(g => g.Qid)
                .ToListAsync(cancellationToken);

            // Get Reviews for same fiscal
            var reviews = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .Where(r => r.IsActive == true &&
                            r.QidNavigation.CompanyId == companyId &&
                            r.CreatedAt >= fiscalStart &&
                            r.CreatedAt <= fiscalEnd &&
                            (
                                r.YearRange == fiscalStartYear.ToString() ||
                                r.YearRange == $"{fiscalStartYear}-{fiscalEndYear}"
                            ))
                .OrderBy(r => r.Qid)
                .ToListAsync(cancellationToken);

            return (goals, reviews, quarters, companyName, companyId, fiscalStart, fiscalEnd);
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

        public async Task<bool> IsKraReviewExistsAsync(int kraId, int reviewerId, CancellationToken ct = default)
        {
            return await _context.GoalKrareviews.AsNoTracking()
                .AnyAsync(r => r.Kraid == kraId && r.ReviewerId == reviewerId && r.IsActive == true, ct);
        }

        public async Task AddGoalKraReviewCommentAsync(GoalKrareviewComment entity, CancellationToken ct = default)
        {
            _context.GoalKrareviewComments.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> IsAllKraReviewedAsync(int goalId, int userId, string evaluationType, CancellationToken ct)
        {
            // Get all KRAs under the goal
            var kraIds = await _context.GoalKras
                .Where(k => k.GoalId == goalId && k.UserId == userId && k.IsActive == true)
                .Select(k => k.Kraid)
                .ToListAsync(ct);

            if (!kraIds.Any())
                return false;

            // Count KRAs reviewed by this user
            var reviewedCount = await _context.GoalKrareviews
                .CountAsync(r => kraIds.Contains(r.Kraid) && r.ReviewerId == userId && r.EvaluationType == evaluationType && r.IsActive == true, ct);

            // Check if all KRAs are reviewed
            return reviewedCount == kraIds.Count;

        }

        public async Task AddGoalKraOverallCommentAsync(GoalKraoverallComment entity, CancellationToken ct)
        {
            await _context.GoalKraoverallComments.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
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
        GetGoalReviewSummaryAsync(int quarterlyReviewId, int userId, long? reviewId = null, CancellationToken ct = default)
        {
            var goal = await _context.QuarterlyReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(g =>
                    g.ReviewId == quarterlyReviewId &&
                    g.IsActive == true,
                    ct);

            if (goal == null)
                return (null, 0, new(), null, new(), null);
            
            bool hasSelfReview = await _context.GoalKrareviews
                .AsNoTracking()
                .AnyAsync(r =>
                    r.QuarterlyReviewId == quarterlyReviewId
                    && r.Kra.UserId == userId
                    && r.ReviewerId == userId
                    && r.EvaluationType == TableConstants.Workforce
                    && r.IsActive == true,
                    ct);

            int goalId = await _context.GoalKras
                .AsNoTracking()
                .Where(k =>
                k.UserId == userId &&
                k.IsActive == true)
                .Select(k => k.GoalId)
                .FirstOrDefaultAsync(ct);

            if (!hasSelfReview)
            {
                //var quarterlyGoal = await _context.QuarterlyGoals
                //    .AsNoTracking()
                //    .Where(g =>
                //    g.Qid == goal.Qid &&
                //    g.CreatedBy == userId &&
                //    g.IsActive == true)
                //    .Select(g => g.GoalId)
                //    .FirstOrDefaultAsync(ct);

                if (goalId == 0)
                {
                    return (goal, 0, new List<GoalKrareview>(), null, new List<GoalKraoverallComment>(), null);
                }

                var emptyReviews = await _context.GoalKras.AsNoTracking().Where(k => k.GoalId == goalId && k.UserId == userId && k.IsActive == true)
                                    .OrderBy(k => k.CreatedAt).Select(k => new GoalKrareview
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
                                            EndDate = k.EndDate
                                        },
                                        EvaluationType = TableConstants.Workforce,
                                        RatingId = 0,
                                        SummaryComment = null,
                                        Status = null,
                                        GoalKrareviewComments = new List<GoalKrareviewComment>()
                                    }).ToListAsync(ct);


                return (goal, goalId, emptyReviews, null, new List<GoalKraoverallComment>(), null);
            }

            var reviews = await _context.GoalKrareviews
                .AsNoTracking()
                .Include(r => r.Kra)
                .Include(r => r.Status)
                .Include(r => r.Rating)
                .Include(r => r.GoalKrareviewComments).ThenInclude(c => c.User)
                .Where(r =>
                    r.QuarterlyReviewId == quarterlyReviewId
                    && r.IsActive == true
                    && (
                        // self-review
                        (r.Kra.UserId == userId &&
                         r.ReviewerId == userId &&
                         r.EvaluationType == TableConstants.Workforce)

                        // manager review ON THIS USER
                        || (r.Kra.UserId == userId &&
                            r.EvaluationType == TableConstants.ReportingManager)
                    ))
                .OrderBy(r => r.Kra.CreatedAt)
                .ToListAsync(ct);

            var overallComments = await _context.GoalKraoverallComments
                .AsNoTracking()
                .Include(c => c.User)
                .Where(c =>
                    c.QuarterlyReviewId == quarterlyReviewId
                    && c.IsActive == true
                    && c.RevieweeId == userId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync(ct);

            var signOff = await _context.WorkforceSignOffComments
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.QuarterlyReviewId == quarterlyReviewId
                    && s.UserId == userId
                    && s.IsActive == true,
                    ct);

            var outcome = await _context.QuarterlyReviewOutcomes
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                o.QuarterlyReviewId == quarterlyReviewId &&
                o.UserId == userId &&
                o.IsActive == true,
                ct);

            return (goal, goalId, reviews, signOff, overallComments, outcome);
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
                .FirstAsync(r => r.ReviewId == quarterlyReviewId && r.IsActive == true, ct);

            var employeesQuery = _context.Users
                .AsNoTracking()
                .Include(u => u.Department)
                .Include(u => u.Designation)
                .Where(u =>
                    u.ReportingTo == managerId &&
                    u.CompanyId == manager.CompanyId &&
                    u.IsActive == true);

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
                .FirstAsync(r => r.ReviewId == quarterlyReviewId && r.IsActive == true, ct);

            var employee = await _context.Users
                .Include(u => u.Department)
                .Include(u => u.Designation)
                .FirstAsync(u => u.UserId == userId && u.ReportingTo == managerId, ct);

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
                .Where(c =>
                    c.QuarterlyReviewId == quarterlyReviewId &&
                    c.RevieweeId == userId &&
                    c.IsActive == true)
                .ToListAsync(ct);

            var signOff = await _context.WorkforceSignOffComments
                .AsNoTracking()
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

        public async Task<bool> HasEmployeeSubmittedOverallCommentForQuarterlyReview(int quarterlyReviewId, int userId, CancellationToken ct)
        {
            return await _context.GoalKraoverallComments
                .AnyAsync(x => x.QuarterlyReviewId == quarterlyReviewId
                            && x.UserId == userId
                            && x.IsActive == true, ct);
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
    int managerId,
    CancellationToken ct)
        {
            return await _context.GoalKrareviews
                .Include(r => r.Status)
                .Where(r =>
                r.QuarterlyReviewId == quarterlyReviewId &&
                r.EvaluationType == TableConstants.ReportingManager &&
                r.ReviewerId == managerId)
                .GroupBy(r => r.Kraid)
                .Select(g => g
                .OrderByDescending(r => r.ReviewId)
                .First())
                .ToListAsync(ct);
        }
    }
}
