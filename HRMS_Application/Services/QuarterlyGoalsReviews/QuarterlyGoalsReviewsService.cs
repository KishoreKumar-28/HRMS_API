using HRMS_Application.Interfaces.QuarterlyGoalsReviews;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReview;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using HRMS_Infrastructure.Repository.QuarterlyGoalsReviewsRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.QuarterlyGoalsReview
{
    public class QuarterlyGoalsReviewsService : IQuarterlyGoalsReviewsService
    {
        private readonly IQuarterlyGoalsReviewsRepository _repo;

        public QuarterlyGoalsReviewsService(IQuarterlyGoalsReviewsRepository repo)
        {
            _repo = repo;
        }

        public async Task<(IEnumerable<QuarterlyGoalGetDto> Goals, IEnumerable<QuarterlyReviewGetDto> Reviews)>
       GetCurrentYearGoalsAndReviewsAsync(int userId, CancellationToken cancellationToken = default)
        {
            var (goals, reviews) = await _repo.GetCurrentYearGoalsAndReviewsAsync(userId, cancellationToken);

            var goalDtos = goals.Select(g => new QuarterlyGoalGetDto
            {
                GoalId = g.GoalId,
                GoalTitle = g.GoalTitle,
                YearRange = g.YearRange,
                CreatedAt = g.CreatedAt,
                IsActive = g.IsActive,
                QuarterTitle = g.QidNavigation?.Title,
                CompanyId = g.QidNavigation?.CompanyId.ToString()
            });

            var reviewDtos = reviews.Select(r => new QuarterlyReviewGetDto
            {
                ReviewId = r.ReviewId,
                ReviewTitle = r.ReviewTitle,
                YearRange = r.YearRange,
                CreatedAt = r.CreatedAt,
                IsActive = r.IsActive,
                QuarterTitle = r.QidNavigation?.Title,
                CompanyId = r.QidNavigation?.CompanyId.ToString()
            });

            return (goalDtos, reviewDtos);
        }

    }
}
