using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// API endpoints for managing exit interview questions and responses.
    /// </summary>
    /// <remarks>
    /// Requires authentication.
    /// Routes are prefixed with <c>api/offboarding/exit-interview</c>.
    /// </remarks>
    [Authorize]
    [Route("api/offboarding/exit-interview")]
    [ApiController]
    /// <summary>
    /// Handles exit interview questions and responses for offboarding.
    /// </summary>
    public sealed class ExitInterviewController : ControllerBase
    {
        private readonly IExitInterviewQuestionService _exitInterviewQuestionService;
        private readonly IExitInterviewResponseService _exitInterviewResponseService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExitInterviewController"/> class.
        /// </summary>
        /// <param name="exitInterviewQuestionService">Service for exit interview questions.</param>
        /// <param name="exitInterviewResponseService">Service for exit interview responses.</param>
        /// <param name="user">Accessor for current user information.</param>
        public ExitInterviewController(
            IExitInterviewQuestionService exitInterviewQuestionService,
            IExitInterviewResponseService exitInterviewResponseService,
            CurrentUserAccessor user)
        {
            _exitInterviewQuestionService = exitInterviewQuestionService ?? throw new ArgumentNullException(nameof(exitInterviewQuestionService));
            _exitInterviewResponseService = exitInterviewResponseService ?? throw new ArgumentNullException(nameof(exitInterviewResponseService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Retrieves exit interview questions for offboarding, optionally filtered by company ID.
        /// </summary>
        /// <param name="companyId">Optional company ID to filter questions (includes global questions).</param>
        /// <returns>List of exit interview questions.</returns>
        [HttpGet("questions")]
        [ProducesResponseType(typeof(IEnumerable<ExitInterviewQuestionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetExitInterviewQuestions([FromQuery] Guid? companyId = null)
        {
            var result = await _exitInterviewQuestionService.GetAllAsync(companyId);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves exit interview responses by offboarding record or employee.
        /// </summary>
        /// <param name="offboardId">Optional offboarding record ID.</param>
        /// <param name="empId">Optional employee ID.</param>
        /// <returns>List of exit interview responses matching the criteria.</returns>
        [HttpGet("responses")]
        [ProducesResponseType(typeof(IEnumerable<ExitInterviewResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetExitInterviewResponses([FromQuery] long? offboardId = null, [FromQuery] int? empId = null)
        {
            if (offboardId == null && (empId == null || empId <= 0))
            {
                var userId = _user.UserIdInt();
                if (userId <= 0)
                    return BadRequest("Invalid empId or offboardId");
                empId = userId;
            }
            var result = (await _exitInterviewResponseService.GetResponsesAsync(offboardId, empId)).ToList();
            return result.Count == 0 ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Saves exit interview responses for an offboarding record.
        /// </summary>
        /// <param name="request">Payload containing offboardId, empId and responses.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("responses/submit")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SaveExitInterviewResponses([FromBody] SaveExitInterviewResponsesRequestDto request)
        {
            if (request == null)
                return BadRequest("Invalid request");

            var createdBy = _user.UserIdInt();
            var message = await _exitInterviewResponseService.SaveAsync(request, createdBy);
            return Ok(new { message });
        }
    }
}
