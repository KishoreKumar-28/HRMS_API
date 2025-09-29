using HRMS_Application.Interfaces.QuarterlyGoalsReviews;
using HRMS_Application.Services.QuarterlyGoalsReview;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReview;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.QuarterlyGoalsReviewsController
{
    [Route("api/[controller]")]
    [Authorize]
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

        [HttpPost("goal")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateGoal([FromBody] QuarterlyGoalDto dto, CancellationToken ct)
        {
            await _service.CreateGoalAsync(dto, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPost("review")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateReview([FromBody] QuarterlyReviewDto dto, CancellationToken ct)
        {
            await _service.CreateReviewAsync(dto, ct);
            return StatusCode(StatusCodes.Status201Created);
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

        /// <summary>
        /// Add a new Goal KRA
        /// </summary>

        [HttpPost("AddGoalKra")]
        public async Task<IActionResult> AddGoalKra([FromBody] GoalKraDto dto, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            await _service.AddGoalKraAsync(dto, userId, ct);

            return StatusCode(StatusCodes.Status201Created, "Goal KRA created successfully (Pending with Manager).");
        }


    }
}
