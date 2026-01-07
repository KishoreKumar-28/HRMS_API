using HRMS_Application.Interfaces.OnboardingManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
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
        private readonly IUserManagementService _userManagementService;
        private readonly CurrentUserAccessor _currentUserAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManageOnboardingController"/> class.
        /// </summary>
        /// <param name="onboardingManagerService">The service used to manage onboarding operations. Cannot be null.</param>
        /// <param name="userManagementService">The service used to manage user operations. Cannot be null.</param>
        /// <param name="currentUserAccessor">The accessor for current user information. Cannot be null.</param>
        public ManageOnboardingController(
            IOnboardingManagerService onboardingManagerService, 
            IUserManagementService userManagementService,
            CurrentUserAccessor currentUserAccessor)
        {
            _onboardingManagerService = onboardingManagerService ?? throw new ArgumentNullException(nameof(onboardingManagerService));
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
            _currentUserAccessor = currentUserAccessor ?? throw new ArgumentNullException(nameof(currentUserAccessor));
        }

        /// <summary>
        /// Retrieves users with pending pre-joining checklist items (new joining checklist pending screen).
        /// </summary>
        /// <param name="paginationQuery">Pagination parameters.</param>
        /// <param name="searchText">Optional search text.</param>
        /// <returns>Paged list of users with preoffer approval status.</returns>
        [HttpGet("/onboarding/checklist-pending")]
        [ProducesResponseType(typeof(PagedResult<PreofferApprovalAllUsersDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPreofferApprovalsPendingUsersAsync([
            FromQuery] PaginationQuery paginationQuery,
            [FromQuery] string? searchText = null)
        {
            try
            {
                var companyId = _currentUserAccessor.CompanyId();
                var type = DocumentTypeConstants.Preoffer;
                var result = await _onboardingManagerService.GetPreofferApprovalsPendingUsersAsync(companyId, type, paginationQuery, searchText);
                return Ok(result);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error retrieving pending checklist users: {ex.Message}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving pending checklist users.");
            }
        }

        /// <summary>
        /// Retrieves a paged list of candidates with their appointment status and progress information.
        /// </summary>
        /// <remarks>
        /// This endpoint displays candidates along with their MRF details, interview progress, 
        /// hiring manager feedback, and overall appointment status. Useful for tracking 
        /// the recruitment and onboarding pipeline.
        /// </remarks>
        /// <param name="paginationQuery">Pagination parameters including page number and page size.</param>
        /// <param name="searchText">Optional search text to filter candidates by name, position, email, or contact number.</param>
        /// <returns>A paged list of candidates with their appointment status information.</returns>
        /// <response code="200">Returns the paged list of appointment status</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("/onboarding/appointment-status")]
        [ProducesResponseType(typeof(PagedResult<AppointmentStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAppointmentStatusAsync(
            [FromQuery] PaginationQuery paginationQuery,
            [FromQuery] string? searchText = null)
        {
            try
            {
                var companyId = _currentUserAccessor.CompanyId();
                var result = await _onboardingManagerService.GetAppointmentStatusAsync(companyId, paginationQuery, searchText);
                return Ok(result);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error retrieving appointment status: {ex.Message}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving appointment status.");
            }
        }

        /// <summary>
        /// Sends a reminder notification to a candidate who has pending onboarding documents.
        /// </summary>
        /// <remarks>Use this endpoint to prompt a single candidate to complete outstanding onboarding
        /// documentation. The operation requires a valid company context and a valid candidate ID.</remarks>
        /// <param name="request">The request containing the candidate ID to receive the reminder. Must not be null and must include a
        /// valid candidate ID.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation. Returns a status code of 200 (OK)
        /// with a success message if the reminder was sent, 400 (Bad Request) if the request is invalid or the reminder could not be sent,
        /// or 500 (Internal Server Error) if an unexpected error occurs.</returns>
        [HttpPost("/onboarding/pending-docs-send-reminder")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SendReminderToPendingDocsCandidateAsync([FromBody] SendReminderToPendingDocsCandidatesRequest request)
        {
            if (request == null || request.CandidateId <= 0)
            {
                return BadRequest("Invalid request. A valid candidate ID is required.");
            }
            try
            {
                var companyId = _currentUserAccessor.CompanyId();
                var result = await _onboardingManagerService.SendReminderToPendingDocsCandidatesAsync(request, companyId);
                
                if (!result)
                {
                    return BadRequest("Failed to send reminder. Candidate may not exist or email could not be sent.");
                }
                
                return Ok(new { success = true, message = "Reminder sent successfully to the candidate." });
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error sending reminder to candidate with pending documents: {ex.Message}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while sending the reminder.");
            }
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
        [ProducesResponseType(typeof(PagedResult<CandidateMrfDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOnboardingUsersAsync([FromQuery] PaginationQuery paginationQuery)
        {
            var userId = _currentUserAccessor.UserIdInt();
            var companyId = _currentUserAccessor.CompanyId();
            var branchId = _currentUserAccessor.BranchId();
            var result = await _onboardingManagerService.GetOnboardingUsers(companyId, paginationQuery, branchId);
            return Ok(result);
        }


        /// <summary>
        /// Retrieves a list of candidates with their Date of Joining information.
        /// </summary>
        /// <remarks>
        /// Requires authenticated user. Supports search functionality across multiple candidate fields.
        /// </remarks>
        /// <param name="paginationQuery">Pagination parameters for the request.</param>
        /// <param name="searchText">Optional search text to filter candidates by name, employee code, email, designation, department, branch, qualification, etc.</param>
        /// <returns>
        /// HTTP 200 with a collection of candidates and their DOJ information, or HTTP 500 on error.
        /// </returns>
        /// <response code="200">Returns the list of candidates with DOJ information</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("/candidates-doj")]
        [ProducesResponseType(typeof(PagedResult<CandidateDojDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCandidatesDojAsync(
            [FromQuery] PaginationQuery paginationQuery,
            [FromQuery] string? searchText = null)
        {
            var userId = _currentUserAccessor.UserIdInt();
            var companyId = _currentUserAccessor.CompanyId();
            var result = await _onboardingManagerService.GetCandidatesDoj(companyId, paginationQuery, searchText);
            return Ok(result);
        }

        /// <summary>
        /// Updates the Date of Joining (DOJ) for a list of selected candidates.
        /// </summary>
        /// <param name="request">The request containing candidate IDs and the new DOJ.</param>
        /// <returns>HTTP 200 if update is successful, 400 for invalid input, 500 for server error.</returns>
        /// <response code="200">DOJ updated successfully</response>
        /// <response code="400">Invalid request</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("update-candidates-doj")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCandidatesDoj([FromBody] UpdateCandidateDojRequest request)
        {
            if (request == null || request.CandidateIds == null || request.CandidateIds.Count == 0)
            {
                return BadRequest("Invalid request. Candidate IDs are required.");
            }

            var result = await _onboardingManagerService.UpdateCandidatesDojAsync(request);
            if (!result)
                return BadRequest("Candidate details were not updated. Please check the logs for more information.");
            return Ok(new { message = "Candidate Date of Joining Updated Successfully" });
        }

        /// <summary>
        /// Updates the Date of Joining (DOJ) for a single candidate.
        /// </summary>
        /// <param name="request">The request containing candidate ID and the new DOJ.</param>
        /// <returns>HTTP 200 if update is successful, 400 for invalid input, 500 for server error.</returns>
        /// <response code="200">DOJ updated successfully</response>
        /// <response code="400">Invalid request</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("update-candidate-doj")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCandidateDoj([FromBody] UpdateSingleCandidateDojRequest request)
        {
            if (request == null || request.CandidateId <= 0)
            {
                return BadRequest("Invalid request. Valid candidate ID is required.");
            }

            var result = await _onboardingManagerService.UpdateCandidateDojAsync(request);
            if (!result)
                return BadRequest("Candidate details were not updated. Please check the logs for more information.");
            return Ok(new { message = "Candidate Date of Joining Updated Successfully" });
        }

        /// <summary>
        /// Fetches candidate details required for workforce creation from TempUsers, PreofferEmployeeDetail, and CandidateScreenings.
        /// </summary>
        /// <param name="request">The request containing candidate ID to fetch details for.</param>
        /// <returns>HTTP 200 with UserInDto containing candidate details, 400 for invalid input, 404 if not found, 500 for server error.</returns>
        /// <response code="200">Returns UserInDto with candidate details</response>
        /// <response code="400">Invalid request</response>
        /// <response code="404">Candidate not found</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("fetch-candidate-details-to-onboard")]
        [ProducesResponseType(typeof(UserInDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> FetchCandidateDetailsToOnboard([FromBody] FetchCandidateDetailsRequest request)
        {
            if (request == null || request.CandidateId <= 0)
            {
                return BadRequest("Invalid request. Valid candidate ID is required.");
            }

            try
            {
                var companyId = _currentUserAccessor.CompanyId();
                var candidateDetails = await _onboardingManagerService.FetchCandidateDetailsForWorkforceAsync(request.CandidateId, companyId);

                if (candidateDetails == null)
                {
                    return NotFound($"Candidate with ID {request.CandidateId} not found or not eligible for workforce creation.");
                }

                return Ok(candidateDetails);
            }
            catch (Exception ex)
            {
                // Log the exception details (you might want to use your logging service here)
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while fetching candidate details.");
            }
        }

        /// <summary>
        /// Creates a new workforce user from candidate data during the onboarding process.
        /// </summary>
        /// <param name="request">The request containing candidate ID and optional field overrides.</param>
        /// <returns>HTTP 201 if workforce creation is successful, 400 for invalid input, 404 if candidate not found, 500 for server error.</returns>
        /// <response code="201">Workforce user created successfully</response>
        /// <response code="400">Invalid request</response>
        /// <response code="404">Candidate not found or not eligible</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("create-workforce")]
        [ProducesResponseType(typeof(CreateWorkforceResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateWorkforce([FromBody] CreateWorkforceFromCandidateRequest request)
        {
            if (request == null || request.CandidateId <= 0)
            {
                return BadRequest("Invalid request. Valid candidate ID is required.");
            }

            try
            {
                var createdBy = _currentUserAccessor.UserIdInt();
                var result = await _onboardingManagerService.CreateWorkforceFromCandidateAsync(request, createdBy);

                if (result == null)
                {
                    return BadRequest("Failed to create workforce user.");
                }

                if (result.StatusCode == 409)
                {
                    return StatusCode(StatusCodes.Status409Conflict, result);
                }

                if (result.UserId == 0)
                {
                    return BadRequest(result);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (Exception ex)
            {
                // Log the exception details
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating workforce user.");
            }
        }

        /// <summary>
        /// Creates a new workforce user directly from provided user details (manual workforce creation).
        /// </summary>
        /// <param name="userDetails">The complete user details for workforce creation.</param>
        /// <returns>HTTP 201 if workforce creation is successful, 400 for invalid input, 500 for server error.</returns>
        /// <response code="201">Workforce user created successfully</response>
        /// <response code="400">Invalid request</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("create-workforce-manual")]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateWorkforceManual([FromBody] UserInDto userDetails)
        {
            if (userDetails == null)
            {
                return BadRequest("Invalid request. User details are required.");
            }

            // Basic validation
            if (string.IsNullOrWhiteSpace(userDetails.UserName) || 
                string.IsNullOrWhiteSpace(userDetails.Email) ||
                userDetails.CompanyId == Guid.Empty)
            {
                return BadRequest("Invalid request. UserName, Email, and CompanyId are required.");
            }

            try
            {
                // Ensure the user is creating for their own company
                var currentUserCompanyId = _currentUserAccessor.CompanyId();
                if (userDetails.CompanyId != currentUserCompanyId)
                {
                    return BadRequest("You can only create workforce users for your own company.");
                }

                // Set UserId to 0 for new user creation
                userDetails.UserId = 0;
                userDetails.ReasonToEdit = userDetails.ReasonToEdit ?? "Manual workforce creation";

                var newUserId = await _userManagementService.CreateUserAsync(userDetails);

                if (newUserId <= 0)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Failed to create workforce user.");
                }

                return StatusCode(StatusCodes.Status201Created, new
                {
                    UserId = newUserId,
                    Message = $"Workforce user created successfully with ID: {newUserId}",
                    UserDetails = new { userDetails.UserName, userDetails.Email, UserId = newUserId }
                });
            }
            catch (Exception ex)
            {
                // Log the exception details
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating workforce user.");
            }
        }
    }
}
