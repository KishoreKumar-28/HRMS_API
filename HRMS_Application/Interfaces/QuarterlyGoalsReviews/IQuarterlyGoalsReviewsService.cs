using HRMS_Domain.Models.DTOs.QuarterlyGoalsReview;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.QuarterlyGoalsReviews
{
    public interface IQuarterlyGoalsReviewsService
    {

        Task CreateGoalAndReviewAsync(QuarterlyGoalReviewDto dto, CancellationToken ct = default);

        Task<(IEnumerable<QuarterlyGoalGetDto> Goals, IEnumerable<QuarterlyReviewGetDto> Reviews)>
            GetCurrentYearGoalsAndReviewsAsync(int userId, CancellationToken cancellationToken = default);

        Task AddGoalKraAsync(GoalKraDto dto, int userId, CancellationToken ct = default);

        Task ReviewGoalKraAsync(int kraId, int managerUserId, string action, CancellationToken ct = default);
    }
}
