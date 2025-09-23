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
                .AnyAsync(g => g.Qid == qId &&
                               g.QidNavigation.CompanyId == companyId &&
                               g.YearRange == yearRange);
        }

        public async Task<bool> ReviewsExists(int qId, Guid companyId, string yearRange, CancellationToken cancellationToken = default)
        {
            return await _context.QuarterlyReviews
                .AnyAsync(r => r.Qid == qId &&
                               r.QidNavigation.CompanyId == companyId &&
                               r.YearRange == yearRange);
        }
    }
}
