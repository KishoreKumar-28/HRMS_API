using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        public async Task<(IEnumerable<QuarterlyGoal> Goals, IEnumerable<QuarterlyReview> Reviews, 
            IEnumerable<GoalKra> Kras, string CompanyName)> GetCurrentYearGoalsAndReviewsAsync(int userId, CancellationToken cancellationToken = default)
        {
            var currentYear = DateTime.UtcNow.Year;

            // Get the user and company
            var user = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

            if (user == null || user.CompanyId == null)
            {
                return (Enumerable.Empty<QuarterlyGoal>(), Enumerable.Empty<QuarterlyReview>(),
                        Enumerable.Empty<GoalKra>(), string.Empty);
            }

            var companyId = user.CompanyId;
            var companyName = user.Company?.Name ?? string.Empty;

            // Fetch goals
            var goals = await _context.QuarterlyGoals
                .AsNoTracking()
                .Include(g => g.QidNavigation)
                .Where(g => g.IsActive == true &&
                            g.QidNavigation.CompanyId == companyId &&
                            ((g.CreatedAt.HasValue && g.CreatedAt.Value.Year == currentYear) ||
                             g.YearRange.Contains(currentYear.ToString())))
                .OrderBy(g => g.Qid)
                .ToListAsync(cancellationToken);

            // Fetch reviews
            var reviews = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .Where(r => r.IsActive == true &&
                            r.QidNavigation.CompanyId == companyId &&
                            ((r.CreatedAt.HasValue && r.CreatedAt.Value.Year == currentYear) ||
                             r.YearRange.Contains(currentYear.ToString())))
                .OrderBy(r => r.Qid)
                .ToListAsync(cancellationToken);

            // Fetch user KRAs (only for current year goals)
            var goalIds = goals.Select(g => g.GoalId).ToList();

            var kras = await _context.GoalKras
                .Include(k => k.Status)
                .Where(k => k.UserId == userId && k.IsActive == true && goalIds.Contains(k.GoalId))
                .ToListAsync(cancellationToken);

            return (goals, reviews, kras, companyName);
        }


        // goalsKra starts here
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

        public async Task<GoalKra?> GetGoalKraByIdAsync(int kraId, CancellationToken ct = default)
        {
            return await _context.GoalKras
                .FirstOrDefaultAsync(k => k.Kraid == kraId && k.IsActive == true, ct);
        }

        public async Task<User?> GetUserWithManagerAsync(int userId, CancellationToken ct = default)
        {
            return await _context.Users
                .Select(u => new User
                {
                    UserId = u.UserId,
                    ReportingTo = u.ReportingTo 
                })
                .FirstOrDefaultAsync(u => u.UserId == userId, ct);
        }

        public async Task UpdateGoalKraAsync(GoalKra entity, CancellationToken ct = default)
        {
            _context.GoalKras.Update(entity);
            await _context.SaveChangesAsync(ct);
        }
    }
}
