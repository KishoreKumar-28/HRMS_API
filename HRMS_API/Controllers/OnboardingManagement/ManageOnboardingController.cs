using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.OnboardingManagement
{
    /// <summary>
    /// Controller for managing onboarding operations.
    /// Provides endpoints to manage onboarding for candidates.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ManageOnboardingController : ControllerBase
    {
        private readonly IOnboardingManagerService _onboardingManagerService;
        private readonly CurrentUserAccessor _currentUserAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManageOnboardingController"/> class.
        /// </summary>
        /// <param name="onboardingManagerService">The service used to manage onboarding operations. Cannot be null.</param>
        /// <param name="currentUserAccessor">The accessor for current user information. Cannot be null.</param>
        public ManageOnboardingController(IOnboardingManagerService onboardingManagerService, CurrentUserAccessor currentUserAccessor)
        {
            _onboardingManagerService = onboardingManagerService ?? throw new ArgumentNullException(nameof(onboardingManagerService));
            _currentUserAccessor = currentUserAccessor ?? throw new ArgumentNullException(nameof(currentUserAccessor));
        }

        /// <summary>
        /// Retrieves a list of users currently in the onboarding process.
        /// </summary>
        /// <remarks>
        /// Requires authenticated user.
        /// </remarks>
        /// <param name="paginationQuery">Pagination parameters for the request.</param>
        /// <returns>
        /// HTTP 200 with a collection of onboarding users, or HTTP 500 on error.
        /// </returns>
        /// <response code="200">Returns the list of onboarding users</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("/candidate-to-onboard")]
        [ProducesResponseType(typeof(IEnumerable<CandidateMrfDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOnboardingUsersAsync([FromQuery] PaginationQuery paginationQuery)
        {
            var userId = _currentUserAccessor.UserIdInt();

            var companyId = _currentUserAccessor.CompanyId();

            var result = await _onboardingManagerService.GetOnboardingUsers(companyId, paginationQuery);
            return Ok(result);
        }
    }
}
