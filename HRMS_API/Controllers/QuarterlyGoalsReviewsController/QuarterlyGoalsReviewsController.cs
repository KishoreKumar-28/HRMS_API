using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.QuarterlyGoalsReviews;
using HRMS_Application.Services.QuarterlyGoalsReview;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReview;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReviews;
using HRMS_Domain.Models.DTOs.QuarterMaster;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Threading;

namespace HRMS_API.Controllers.QuarterlyGoalsReviewsController
{
    /// <summary>
    /// Controller for managing quarterly goals and reviews.
    /// </summary>
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class QuarterlyGoalsReviewsController : ControllerBase
    {
        private readonly IQuarterlyGoalsReviewsService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        private readonly IUserPermissionValidator _permissionValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuarterlyGoalsReviewsController"/> class.
        /// </summary>
        /// <param name="service">Service for quarterly goals and reviews operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        public QuarterlyGoalsReviewsController(IQuarterlyGoalsReviewsService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        /// <summary>
        /// Create Goal Review 
        /// </summary>
        [HttpPost("goal/review")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateGoalReview([FromBody] QuarterlyGoalReviewDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)           
                return Unauthorized("Invalid user information in token.");

            if (!await _user.HasPermissionAsync(userId, _options.GoalsReviewsConfiguration.GoalsReviewsManage) || _user.IsSuperAdmin() == true)
                return Forbid("You do not have permission to create Quartely Goal and Review configurations.");

            await _service.CreateGoalAndReviewAsync(dto, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Get company goals and reviews for user
        /// </summary>
        
        [HttpGet("{userId:int}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCompanyGoalsAndReviews(int userId, CancellationToken ct)
        {
            var tokenUserId = _user.UserIdInt();
            if (tokenUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn) || tokenUserId != userId)
            {
                return Forbid("You are not allowed to view other users' goals and reviews.");
            }

            var (goals, reviews) = await _service.GetCurrentYearGoalsAndReviewsAsync(userId, ct);
            
            if (!goals.Any() && !reviews.Any())
                return NotFound("Quarterly cycle is not assigned for this user");

            return Ok(new
            {
                Goals = goals,
                Reviews = reviews
            });
        }

        /// <summary>
        /// Retrieves the details of a specific goal for the current user.
        /// </summary>
        /// <param name="goalId">The unique identifier of the goal to retrieve.</param>
        /// <param name="ct">A cancellation token for the asynchronous operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the goal details if found; 
        /// otherwise, returns 401 if the user is unauthorized or 404 if the goal is not found.
        /// </returns>
        [HttpGet("get-goal-details/{goalId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetGoalDetailsAsync(int goalId, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var result = await _service.GetGoalDetailsByIdAsync(goalId, userId, ct);

            if (result == null)
                return NotFound(new { message = $"Goal with ID {goalId} not found." });

            return Ok(result);
        }



        /// <summary>
        /// Get all company quarter goals and reviews (Q1–Q4) for Reporting head
        /// </summary>

        [HttpGet("reporting/{managerId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetQuarterGoalsAndReviews(int managerId, CancellationToken ct)
        {
            var tokenUserId = _user.UserIdInt();
            if (tokenUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (tokenUserId != managerId)
            {
                return Forbid("Managers can only view their team's goals and reviews.");
            }

            var cycles = await _service.GetManagerQuarterGoalsAndReviewsAsync(managerId, ct);

            if (cycles == null || !cycles.Any())
                return NotFound("No goals or reviews found for the current appraisal cycles.");

            return Ok(cycles);
        }


        /// <summary>
        /// Gets the list of employees reporting to the logged-in manager for a given goal.
        /// </summary>
        /// <remarks>
        /// This API returns a paginated list of employees under the manager along with
        /// their goal submission status and approval status.
        ///
        /// Use this API for the **manager employee listing screen**.
        ///  
        /// - If <paramref name="userId"/> is provided, only that employee will be returned.
        /// - Supports search by employee name, department, or designation.
        /// - Does NOT return KRA details (summary view only).
        /// </remarks>
        /// <param name="goalId">
        /// The unique identifier of the goal for which employees are being listed.
        /// </param>
        /// <param name="userId">
        /// (Optional) Specific employee ID to filter the result.
        /// </param>
        /// <param name="search">
        /// (Optional) Search text to filter employees by name, department, or designation.
        /// </param>
        /// <param name="pageNumber">
        /// Page number for pagination (default is 1).
        /// </param>
        /// <param name="pageSize">
        /// Number of records per page (default is 10).
        /// </param>
        /// <param name="ct">
        /// Cancellation token.
        /// </param>
        /// <returns>
        /// A paginated list of employees with goal submission and approval status.
        /// </returns>
        /// <response code="200">
        /// Returns the employee list successfully.
        /// </response>
        /// <response code="401">
        /// Returned when the logged-in user is not authorized.
        /// </response>
        /// <response code="500">
        /// Returned when an internal server error occurs.
        /// </response>

        // new goals employee list for manager

        [HttpGet("manager/{goalId}/employees")]
        public async Task<IActionResult> GetManagerEmployeesForGoal(
            int goalId,
            [FromQuery] int? userId,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            int managerId = _user.UserIdInt();
            if (managerId <= 0) return Unauthorized();

            var result = await _service.GetManagerEmployeesForGoalAsync(
                managerId, goalId, userId, search, pageNumber, pageSize, ct);

            return Ok(result);
        }

        /// <summary>
        /// Gets detailed goal and KRA information for a specific employee under the manager.
        /// </summary>
        /// <remarks>
        /// This API returns **complete goal details** for a selected employee, including:
        /// - Goal information
        /// - All KRAs under the goal
        /// - KRA statuses and approval state
        ///
        /// Use this API when the manager clicks an employee from the list
        /// to view detailed goal and KRA information.
        /// </remarks>
        /// <param name="goalId">
        /// The unique identifier of the goal.
        /// </param>
        /// <param name="userId">
        /// The unique identifier of the employee.
        /// </param>
        /// <param name="ct">
        /// Cancellation token.
        /// </param>
        /// <returns>
        /// Detailed goal and KRA information for the specified employee.
        /// </returns>
        /// <response code="200">
        /// Returns the employee goal details successfully.
        /// </response>
        /// <response code="401">
        /// Returned when the logged-in user is not authorized.
        /// </response>
        /// <response code="404">
        /// Returned when the employee or goal is not found.
        /// </response>
        /// <response code="500">
        /// Returned when an internal server error occurs.
        /// </response>

        // goal's of the employee listing to manager
        [HttpGet("manager/{goalId}/employee/{userId}")]
        public async Task<IActionResult> GetManagerEmployeeGoalDetail(
    int goalId,
    int userId,
    CancellationToken ct)
        {
            int managerId = _user.UserIdInt();
            if (managerId <= 0) return Unauthorized();

            var result = await _service.GetManagerEmployeeGoalDetailAsync(
                managerId, goalId, userId, ct);

            return Ok(result);
        }


        /// <summary>
        /// Add a new Goal KRA
        /// </summary>

        [HttpPost("AddGoalKra")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddGoalKra([FromBody] GoalKraBulkCreateDto dto, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (dto == null)
                return BadRequest(new { message = "GoalKra request cannot be null." });
            try
            {
                await _service.AddGoalKrasBulkAsync(dto, userId, ct);
                return StatusCode(StatusCodes.Status201Created, new
                {
                    message = "Goal KRA created successfully",
                    data = new
                    {
                        status = TableConstants.PendingWithManager
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while creating Goal KRA."
                });
            }
        }

        /// <summary>
        /// Allows an employee to submit their final sign-off comment for the quarterly review.
        /// </summary>
        /// <param name="dto">Sign-off comment and quarterly review reference.</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Success message.</returns>
        [HttpPost("workforce/signoff")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SubmitWorkforceSignOffAsync(
            [FromBody] WorkforceSignOffCreateDto dto,
            CancellationToken ct)
        {
            int tokenUserId = _user.UserIdInt();

            if (dto.EmployeeUserId != tokenUserId)
            {
                return Unauthorized(new
                {
                    message = "You are not authorized to submit sign-off for another user."
                });
            }

            await _service.SubmitSignOffAsync(dto, tokenUserId, ct);

            return Ok(new
            {
                message = "Sign-off comment submitted successfully.",
                dto.QuarterlyReviewId,
                submittedBy = tokenUserId
            });
        }




        /// <summary>
        /// Qurterly Goal KRA approve and reject for the reporting manager
        /// </summary>

        [HttpPost("{goalId:int}/approve")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReviewGoalKra(
            int goalId,
            [FromQuery] int userId,
            [FromQuery] string action,
            CancellationToken ct)
        {
            var managerUserId = _user.UserIdInt();

            await _service.ReviewGoalKraAsync(goalId, userId, managerUserId, action, ct);

            return Ok(new { Message = $"Goal KRA approved successfully." });
        }

        #region Master for list Rating Definition

        /// <summary>
        /// Create the rating definition
        /// </summary>
        [HttpPost("ratinglistcreate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] RatingDefinitionCreateDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = _user.UserIdInt();

            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            await _service.CreateRatingDefinitionAsync(dto, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Get all ratings or a specific one by ID
        /// </summary>
        [HttpGet("ratinglist")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync([FromQuery] short? id, CancellationToken ct)
        {
            var result = await _service.GetRatingDefinitionsAsync(id, ct);
            return Ok(result);
        }
        #endregion


        #region Goal Kra review methods

        /// <summary>
        /// Creates a new KRA Review (Employee self-review with optional summary comment).
        /// </summary>
        /// <param name="dto">Review details including Rating and Comment.</param>
        /// <returns>ActionResult with success message.</returns>
        /// 
        [HttpPost("kra-review-create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateKraReviewAsync([FromBody] GoalKraReviewBulkCreateDto dto, CancellationToken ct)
        {
            Guard.NotNull(dto, nameof(dto));

            var userId = _user.UserIdInt();

            if (userId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            await _service.CreateKraReviewsBulkAsync(dto, userId, ct);

            return StatusCode(StatusCodes.Status201Created, "KRA review created successfully.");
        }

        /// <summary>
        /// c (Key Result Area) as part of the quarterly goals review process.
        /// </summary>
        /// <param name="dto">The data transfer object containing the overall comment details.</param>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the operation.
        /// Returns 200 OK with a success message if the comment is submitted successfully,
        /// or 401 Unauthorized if the user identity is invalid or missing.
        /// </returns>
        [HttpPost("create-overall-comment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateKraOverallCommentAsync([FromBody] GoalKraOverallCommentCreateDto dto, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            await _service.CreateKraOverallCommentAsync(dto, userId, ct);
            return Ok(new { message = "Overall comment submitted successfully." });
        }

        /// <summary>
        /// Get Quarterly Goal/KRA Review Summary for a specific QuarterlyReviewId.
        /// </summary>
        /// <param name="quarterlyReviewId">The quarterly review ID (Q1, Q2, etc.)</param>
        /// <param name="reviewId">Optional single review filter</param>
        /// <param name="ct">Cancellation token</param>
        [HttpGet("get-summary")]
        public async Task<IActionResult> GetGoalReviewSummaryAsync([FromQuery] int quarterlyReviewId, [FromQuery] int? reviewId, CancellationToken ct)
        {
            int userId = _user.UserIdInt();

            if (userId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            var result = await _service.GetGoalReviewSummaryAsync(quarterlyReviewId, userId, reviewId, ct);
            if (result == null)
                return NotFound($"No review found for QuarterlyReviewId: {quarterlyReviewId}");

            return Ok(result);
        }

        /// <summary>
        /// Retrieves a paginated list of employees reporting to the logged-in manager
        /// for a specific quarterly review cycle.
        /// </summary>
        /// <remarks>
        /// This API is a lightweight endpoint intended for listing employees only.
        /// It does not load KRA reviews, comments, sign-off details, or nine-box outcomes.
        /// 
        /// Optional filters:
        /// - <paramref name="userId"/>: Fetches a specific employee under the manager.
        /// - <paramref name="search"/>: Filters employees by name, department, designation,
        ///   email, or employee code.
        /// 
        /// This endpoint is optimized for performance and is typically used to populate
        /// manager dashboards or employee listing screens.
        /// </remarks>
        /// <param name="quarterlyReviewId">The unique identifier of the quarterly review cycle.</param>
        /// <param name="userId">
        /// Optional employee user ID. If provided, only that employee’s record is returned.
        /// </param>
        /// <param name="search">
        /// Optional search keyword to filter employees by name, department, designation,
        /// email, or employee code.
        /// </param>
        /// <param name="pageNumber">The page number for pagination (default is 1).</param>
        /// <param name="pageSize">The number of records per page (default is 10).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// A paginated list of employees reporting to the manager for the given review cycle.
        /// </returns>

        [HttpGet("manager/kra-reviews/{quarterlyReviewId}/employees")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetManagerEmployeesForReviewAsync(
    int quarterlyReviewId,
    [FromQuery] int? userId,
    [FromQuery] string? search,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken ct = default)
        {
            int managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            var result = await _service.GetManagerEmployeesForReviewAsync(
                managerId,
                quarterlyReviewId,
                userId,
                search,
                pageNumber,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
                return NotFound(new { message = "No employees found for this review cycle." });

            return Ok(result);
        }


        /// <summary>
        /// Retrieves detailed goal and KRA review information for a specific employee
        /// under the logged-in manager for a given quarterly review cycle.
        /// </summary>
        /// <remarks>
        /// This API returns the complete review details for one employee, including:
        /// - Goal and KRA reviews
        /// - Ratings and status
        /// - Review comments
        /// - Overall comments
        /// - Sign-off information
        /// - Nine-box outcome (if available)
        /// 
        /// This endpoint is intentionally heavy and should be used only when
        /// detailed review information is required (for example, when a manager
        /// opens an employee’s review details page).
        /// </remarks>
        /// <param name="quarterlyReviewId">The unique identifier of the quarterly review cycle.</param>
        /// <param name="userId">The user ID of the employee whose review details are requested.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// The detailed goal and KRA review data for the specified employee.
        /// </returns>

        [HttpGet("manager/kra-reviews/{quarterlyReviewId}/employee/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeGoalKraReviewAsync(
            int quarterlyReviewId,
            int userId,
            CancellationToken ct = default)
        {
            int managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            if (userId <= 0)
                return BadRequest("Invalid employee id.");

            var result = await _service.GetEmployeeReviewDetailAsync(
                managerId,
                quarterlyReviewId,
                userId,
                ct);

            if (result == null)
                return NotFound(new { message = "No review data found for this employee." });

            return Ok(result);
        }


        #region Manager review kra and comment

        /// <summary>
        /// Allows a manager to submit ratings, summary comments, and reply comments
        /// for employee KRA (Key Result Area) reviews within a specific quarterly review cycle.
        /// Additionally, the manager can provide an overall reply comment for the employee's
        /// performance in that review cycle.
        /// </summary>
        /// <param name="dto">
        /// Contains the list of individual KRA review ratings, comments, and optional overall comment
        /// for a specific employee under review.
        /// </param>
        /// <param name="ct">Cancellation token for the async operation.</param>
        /// <returns>
        /// Returns a success message upon successful submission of the manager’s KRA review and comments.
        /// </returns>
        [HttpPost("manager/kra-reviews/reply")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddManagerKraAndOverallReplyAsync([FromBody] ManagerKraReviewBulkDto dto, CancellationToken ct = default)
        {
            int managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized(new { message = "Invalid or missing user identity." });

            if (dto == null || dto.Reviews == null || dto.Reviews.Count == 0)
                return BadRequest(new { message = "At least one KRA review must be provided." });

            await _service.AddManagerKraAndOverallReplyAsync(dto, managerId, ct);

            return Ok(new
            {
                message = "Manager review and comments submitted successfully.",
                dto.QuarterlyReviewId,
                dto.EmployeeId,
                submittedBy = managerId
            });
        }

        /// <summary>
        /// Allows the Reporting Manager to approve or reject the employee’s Quarterly Review.
        /// </summary>
        /// <param name="quarterlyReviewId">Quarterly Review ID.</param>
        /// <param name="userId">Employee UserId under review.</param>
        /// <param name="action">Approve or Reject.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpPost("{quarterlyReviewId:int}/review")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReviewQuarterlyReview(
            int quarterlyReviewId,
            [FromQuery] int userId,
            [FromQuery] string action,
            CancellationToken ct)
        {
            var managerUserId = _user.UserIdInt();
            if (managerUserId <= 0)
                return Unauthorized(new { message = "Invalid or missing user identity." });

            await _service.ReviewQuarterlyReviewAsync(
                quarterlyReviewId,
                userId,
                managerUserId,
                action,
                ct);

            return Ok(new
            {
                Message = $"Quarterly Review {action} successfully."
            });
        }


        #endregion


        #endregion

        /// <summary>
        /// Allows the employee to dispute the manager's review and mark the status as "Disputed by Employee".
        /// </summary>
        /// <param name="quarterlyReviewId">Quarterly Review ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Returns success message if the dispute is submitted.</returns>
        [HttpPost("{quarterlyReviewId:int}/dispute")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DisputeManagerReview(int quarterlyReviewId, CancellationToken ct)
        {
            var employeeId = _user.UserIdInt();
            if (employeeId <= 0)
                return Unauthorized(new { message = "Invalid or missing user identity." });

            await _service.DisputeManagerReviewAsync(
                quarterlyReviewId,
                employeeId,
                ct);
            
            return Ok(new
            {
                Message = "Manager review disputed successfully."
            });
        }

        /// <summary>
        /// Gets the logged-in employee's score summary for a quarterly review.
        /// Shows both employee self score and manager score.
        /// </summary>
        /// <param name="quarterlyReviewId">Quarterly Review ID</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Score summary</returns>
        [HttpGet("my-score")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetMyScore(
            [FromQuery] int quarterlyReviewId,
            CancellationToken ct)
        {
            int employeeId = _user.UserIdInt();
            if (employeeId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            var result = await _service.GetMyScoreSummaryAsync(
                quarterlyReviewId,
                employeeId,
                ct);

            if (result == null)
                return NotFound(new { message = "Score summary not found." });

            return Ok(result);
        }


        /// <summary>
        /// Gets score summary for a reporting employee under the logged-in manager.
        /// Shows both employee self score and manager score.
        /// </summary>
        /// <param name="quarterlyReviewId">Quarterly Review ID</param>
        /// <param name="employeeId">Employee User ID</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Score summary</returns>
        [HttpGet("my-team-employee-score")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetMyTeamEmployeeScore(
            [FromQuery] int quarterlyReviewId,
            [FromQuery] int employeeId,
            CancellationToken ct)
        {
            int managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid or missing user identity.");

            if (employeeId <= 0)
                return BadRequest("Invalid employee id.");           

            var result = await _service.GetMyTeamEmployeeScoreSummaryAsync(
                quarterlyReviewId,
                employeeId,
                managerId,
                ct);

            if (result == null)
                return NotFound(new { message = "Score summary not found for this employee." });

            return Ok(result);
        }

        #region Quarterly Structure Creation

        /// <summary>
        /// Creates quarterly goals and reviews for all quarters in a specific appraisal cycle (HR Admin operation).
        /// </summary>
        /// <param name="dto">Contains the cycle ID to create goals/reviews for.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Created goals and reviews with generated IDs and formatted titles.</returns>
        /// <response code="200">Goals and reviews created successfully.</response>
        /// <response code="400">Cycle doesn't have 4 quarters, or goals/reviews already exist.</response>
        /// <response code="404">Appraisal cycle not found.</response>
        /// <response code="401">User not authenticated.</response>
        /// <remarks>
        /// This is an HR/Admin-only operation that automatically generates:
        /// - 4 Quarterly Goals (Q1-Q4) with proper year calculation
        /// - 4 Quarterly Reviews (Q1-Q4) with proper year calculation  
        /// - 1 Annual Review linked to Q4's quarter
        /// 
        /// The system calculates year ranges based on the cycle start date:
        /// - If a quarter starts before the cycle start month, it's in the next year
        /// - Otherwise, it's in the cycle start year
        /// 
        /// Example for cycle Jul 2025 - Jun 2026:
        /// - Q1 Goal [Jul 2025 - Sep 2025]
        /// - Q2 Goal [Oct 2025 - Dec 2025]
        /// - Q3 Goal [Jan 2026 - Mar 2026]
        /// - Q4 Goal [Apr 2026 - Jun 2026]
        /// - Annual Review [Jul 2025 – Jun 2026] (Qid = Q4)
        /// 
        /// Duplicate prevention: Fails if any goals/reviews already exist for this cycle.
        /// </remarks>
        [HttpPost("create-quarterly-structure")]
        [ProducesResponseType(typeof(QuarterlyStructureResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateQuarterlyStructure(
            [FromBody] QuarterlyStructureCreateDto dto,
            CancellationToken ct)
        {
            int hrUserId = _user.UserIdInt();
            if (hrUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var result = await _service.CreateQuarterlyStructureAsync(dto, hrUserId, ct);

            return Ok(result);
        }

        /// <summary>
        /// Gets all appraisal cycles or a specific cycle with quarter-wise goals and reviews for HR (with pagination and search).
        /// </summary>
        /// <param name="cycleId">Optional cycle ID to get a specific cycle. If null, returns all cycles.</param>
        /// <param name="search">Optional search term to filter cycles by name (case-insensitive).</param>
        /// <param name="pageNo">Page number (default: 1).</param>
        /// <param name="pageSize">Number of items per page (default: 10).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Paginated list of cycles with quarters, goals, and reviews.</returns>
        /// <response code="200">Successfully retrieved cycle data.</response>
        /// <response code="401">User not authenticated or invalid company.</response>
        /// <remarks>
        /// This endpoint returns a hierarchical structure with pagination support:
        /// - Cycle → Quarters → Goals + Reviews
        /// 
        /// Each quarter contains:
        /// - All active goals for that quarter
        /// - All active reviews for that quarter (including annual review on Q4)
        /// 
        /// Usage examples:
        /// - Get all cycles (page 1): `GET /api/QuarterlyGoalsReviews/quarterly-structure?pageNo=1&amp;pageSize=10`
        /// - Search cycles: `GET /api/QuarterlyGoalsReviews/quarterly-structure?search=FY&amp;pageNo=1&amp;pageSize=10`
        /// - Get specific cycle: `GET /api/QuarterlyGoalsReviews/quarterly-structure?cycleId=1&amp;pageNo=1&amp;pageSize=10`
        /// 
        /// Response includes:
        /// - `items`: Array of cycle data
        /// - `totalCount`: Total number of matching cycles
        /// - `pageNo`: Current page number
        /// - `pageSize`: Items per page
        /// - `totalPages`: Calculated total pages
        /// </remarks>
        [HttpGet("quarterly-structure")]
        [ProducesResponseType(typeof(HrQuarterlyStructurePagedDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetQuarterlyStructure(
            [FromQuery] int? cycleId,
            [FromQuery] string? search,
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            Guid companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            // Validate pagination parameters
            if (pageNo < 1)
                pageNo = 1;
            if (pageSize < 1 || pageSize > 100)
                pageSize = 10;

            var result = await _service.GetQuarterlyStructureForHrAsync(
                companyId, cycleId, search, pageNo, pageSize, ct);

            return Ok(result);
        }

        #endregion


        /// <summary>
        /// HR Dashboard – List appraisal cycles with quarters, goals and reviews.
        /// Default shows current FY. Past FY can be filtered.
        /// </summary>
        [HttpGet("dashboard")]
        [ProducesResponseType(typeof(PagedResult<ManagerCycleGoalsReviewsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetHrDashboardAsync(
            [FromQuery] string? fy,
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {

            Guid companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            if (pageNo <= 0 || pageSize <= 0)
                return BadRequest("PageNo and PageSize must be greater than zero.");

            var result = await _service.GetHrDashboardAsync(
                companyId,
                fy,
                pageNo,
                pageSize,
                ct);

            return Ok(result);
        }

        [HttpGet("hr/employees-for-goal")]
        [ProducesResponseType(typeof(PagedResult<HrGoalEmployeeGetDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHrEmployeesForGoalAsync(
    [FromQuery] int goalId,
    [FromQuery] int? departmentId,
    [FromQuery] int? userId,
    [FromQuery] string? search,
    [FromQuery] int pageNo = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken ct = default)
        {
            Guid companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            var result = await _service.GetHrEmployeesForGoalAsync(
                companyId,
                goalId,
                departmentId,
                userId,
                search,
                pageNo,
                pageSize,
                ct);

            return Ok(result);
        }


        [HttpGet("hr/employees-for-review")]
        [ProducesResponseType(typeof(PagedResult<HrEmployeeReviewListDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHrEmployeesForReviewAsync(
    [FromQuery] int quarterlyReviewId,
    [FromQuery] int? departmentId,
    [FromQuery] string? search,
    [FromQuery] int pageNo = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken ct = default)
        {
            Guid companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            var result = await _service.GetHrEmployeesForReviewAsync(
                companyId,
                quarterlyReviewId,
                departmentId,
                search,
                pageNo,
                pageSize,
                ct);

            return Ok(result);
        }

        [HttpGet("hr/goal-employee-detail")]
        [ProducesResponseType(typeof(HrGoalEmployeeDetailDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHrEmployeeGoalDetailAsync(
    [FromQuery] int goalId,
    [FromQuery] int userId,
    CancellationToken ct = default)
        {
            Guid companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            var result = await _service.GetHrEmployeeGoalDetailAsync(
                companyId, goalId, userId, ct);

            return Ok(result);
        }


        [HttpGet("hr/quarterly-review-detail")]
        public async Task<IActionResult> GetHrQuarterlyReviewDetail(
    int quarterlyReviewId,
    int userId,
    CancellationToken ct)
        {
            Guid companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            return Ok(await _service.GetHrEmployeeQuarterlyReviewDetailAsync(
                companyId, quarterlyReviewId, userId, ct));
        }


        [HttpPost("annual-review/{annualReviewId:int}/review")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ReviewAnnualReviewByHr(
    int annualReviewId,
    [FromQuery] int userId,
    [FromQuery] string action,
    CancellationToken ct)
        {
            var hrUserId = _user.UserIdInt();
            if (hrUserId <= 0)
                return Unauthorized("Invalid HR user.");

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company context.");

            await _service.ReviewAnnualReviewByHrAsync(
                annualReviewId,
                userId,
                hrUserId,
                companyId,
                action,
                ct);

            return Ok(new
            {
                Message = $"Annual Review {action} successfully."
            });
        }


    }
}
