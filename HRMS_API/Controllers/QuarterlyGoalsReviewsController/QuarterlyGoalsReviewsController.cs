using HRMS_Application.Interfaces.QuarterlyGoalsReviews;
using HRMS_Application.Services.QuarterlyGoalsReview;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.QuarterlyGoalsReviewsController
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuarterlyGoalsReviewsController : ControllerBase
    {
        private readonly IQuarterlyGoalsReviewsService _service;
        private readonly CurrentUserAccessor _user;

        public QuarterlyGoalsReviewsController(IQuarterlyGoalsReviewsService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyGoalsAndReviews(int userId, CancellationToken ct)
        {
            var (goals, reviews) = await _service.GetCurrentYearGoalsAndReviewsAsync(userId, ct);
            
            if (!goals.Any() && !reviews.Any())
                return NotFound("No goals or reviews found for the current year.");

            return Ok(new
            {
                Goals = goals,
                Reviews = reviews
            });
        }
    }
}
