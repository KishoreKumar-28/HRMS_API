using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security;

namespace HRMS_API.Controllers.TalentAcquisition
{
    /// <summary>
    /// Controller for scheduling and managing interviews (create, update, delete, feedback and retrieval).
    /// </summary>
    [Route("api/interviews")]
    [ApiController]
    [Produces("application/json")]
    public class InterviewController : ControllerBase
    {
        private readonly IInterviewService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Constructor.
        /// </summary>
        public InterviewController(IInterviewService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Get candidates with their interviews (company/branch scoped).
        /// </summary>
        /// <remarks>
        /// Returns a paged list of candidates along with interview details. Supports optional filtering by candidate,
        /// activity, interview status and text search.
        /// </remarks>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="candidateScreeningId">Optional CandidateScreeningId to filter.</param>
        /// <param name="isActive">Optional active flag for candidates/interviews.</param>
        /// <param name="statusId">Optional interview status id to filter interviews.</param>
        /// <param name="searchText">Optional free text search applied to candidate fields.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <returns>Paged result of candidates with interview DTOs.</returns>
        [HttpGet("candidate-with-interviews")]
        [ProducesResponseType(typeof(PagedResult<CandidateScreeningDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCandidatesWithInterviews(
            CancellationToken ct,
            int? candidateScreeningId = null,
            bool? isActive = null,
            int? statusId = null,  // This is interview status
            string? searchText = null,
            int pageNo = 1,
            int pageSize = 10)
        {
            Guid companyId = _user.CompanyId();
            short? branchId = (short?)_user.BranchId();

            var result = await _service.GetCandidatesWithInterviewsAsync(
                candidateScreeningId,
                isActive,
                statusId,
                searchText,
                pageNo,
                pageSize,
                companyId,
                branchId,
                ct);

            return Ok(result);
        }

        /// <summary>
        /// Create (schedule) a new interview.
        /// </summary>
        /// <param name="dto">InterviewCreateDto containing scheduling info.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>200 OK on success, 401 if token invalid, 500 on failure.</returns>
        [HttpPost("create")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public async Task<IActionResult> CreateInterview([FromBody] InterviewCreateDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.CreateInterviewAsync(dto, loggedInUserId, ct);
            return result ? Ok("Interview created successfully.") : StatusCode(500, "Failed to create interview.");
        }

        /// <summary>
        /// Update an existing interview (reschedule / change interviewers / times).
        /// </summary>
        /// <param name="dto">InterviewUpdateDto containing updated interview details (must include InterviewId).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>200 OK on success, 401 if token invalid, 404 if interview not found.</returns>
        [HttpPut("update")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> UpdateInterview([FromBody] InterviewUpdateDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.UpdateInterviewAsync(dto, loggedInUserId, ct);
            return result ? Ok("Interview updated successfully.") : NotFound("Interview not found.");
        }

        /// <summary>
        /// Delete (soft/delete) an interview.
        /// </summary>
        /// <param name="interviewId">Interview id to delete.</param>
        /// <param name="reasonToDelete">Optional reason provided via header 'Reason'.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>200 OK on success, 401 if token invalid, 404 if interview not found.</returns>
        [HttpDelete("delete")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeleteInterview(
            int interviewId,
            [FromHeader(Name = "Reason")] string? reasonToDelete,
            CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateDelete, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.DeleteInterviewAsync(interviewId, loggedInUserId, reasonToDelete, ct);

            return result
                ? Ok("Interview deleted successfully.")
                : NotFound("Interview not found.");
        }

        /// <summary>
        /// Get the interviews assigned to the logged-in user (grouped by candidate).
        /// </summary>
        /// <param name="candidateId">Optional candidate id filter.</param>
        /// <param name="interviewId">Optional interview id filter.</param>
        /// <param name="isActive">Optional activity filter (default true).</param>
        /// <param name="statusId">Optional interview status id filter.</param>
        /// <param name="isInterviewComplete">Optional flag to filter completed interviews.</param>
        /// <param name="searchText">Optional free-text search applied to candidate fields.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Paged result of candidates with interviews and feedback.</returns>
        [HttpGet("my-interviews")]
        [ProducesResponseType(typeof(PagedResult<CandidateWithInterviewsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public async Task<IActionResult> GetCandidateInterviews(
            int? candidateId = null,
            int? interviewId = null,
            bool? isActive = true,
            int? statusId = null,
            bool? isInterviewComplete = null,
            string? searchText = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.ScheduleInterview, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.GetCandidateInterviewsWithFeedbackAsync(
                loggedInUserId,
                candidateId,
                interviewId,
                isActive,
                statusId,
                isInterviewComplete,
                searchText,
                pageNo,
                pageSize,
                ct);

            return Ok(result);
        }

        /// <summary>
        /// Update interview feedback and optionally interview status.
        /// </summary>
        /// <param name="dto">UpdateInterviewFeedbackDto containing InterviewId and feedback fields.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>200 OK on success, 400 for bad request, 401 if token invalid, 404 if interview not found.</returns>
        [HttpPut("feedback")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> UpdateFeedback(
            [FromBody] UpdateInterviewFeedbackDto dto,
            CancellationToken ct)
        {
            if (dto == null)
                return BadRequest(new { Message = "Invalid request payload." });

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (dto.InterviewId <= 0)
                return BadRequest(new { Message = "InterviewId is required in the request body." });


            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.ScheduleInterview, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.UpdateInterviewFeedbackAsync(dto, loggedInUserId, ct);

            if (!result)
                return NotFound(new { Message = "Interview not found or could not be updated." });

            return Ok(new
            {
                Message = "Feedback and status updated successfully."
            });
        }
    }
}
