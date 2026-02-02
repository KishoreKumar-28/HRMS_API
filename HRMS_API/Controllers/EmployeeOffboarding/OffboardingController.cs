using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// API endpoints for managing the employee offboarding (resignation) workflow.
    /// </summary>
    /// <remarks>
    /// Requires authentication.
    /// 
    /// Routes are prefixed with <c>api/[controller]</c>.
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public sealed class OffboardingController : ControllerBase
    {
        private readonly IOffboardService _service;
        private readonly IOffboardExitTypeService _exitTypeService;
        private readonly IOffboardingDocService _offboardingDocService;
        private readonly IOffboardingEmailService _offboardingEmailService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="OffboardingController"/> class.
        /// </summary>
        /// <param name="service">Service for employee offboarding operations.</param>
        /// <param name="exitTypeService">Service for offboard exit type operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public OffboardingController(
            IOffboardService service,
            IOffboardExitTypeService exitTypeService,
            IOffboardingDocService offboardingDocService,
            IOffboardingEmailService offboardingEmailService,
            CurrentUserAccessor user)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _exitTypeService = exitTypeService ?? throw new ArgumentNullException(nameof(exitTypeService));
            _offboardingDocService = offboardingDocService ?? throw new ArgumentNullException(nameof(offboardingDocService));
            _offboardingEmailService = offboardingEmailService ?? throw new ArgumentNullException(nameof(offboardingEmailService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Initiates a resignation request for an employee.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingActionSelf</c>
        /// </remarks>
        /// <param name="request">The resignation request details.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Initiate([FromBody] InitiateResignationRequestDto request, CancellationToken ct)
        {
            var createdBy = _user.UserIdInt();

            var canInitiate = await _user.HasPermissionAsync(createdBy, PermissionConstants.OffboardingManagement.OffboardingActionSelf, ct);
            if (!canInitiate)
                return Forbid();

            var result = await _service.InitiateResignationAsync(request, createdBy);
            return result == null ? BadRequest("Could not initiate resignation") : Ok(result);
        }

        /// <summary>
        /// Retrieves offboarding constants including states, roles, decisions, resignation reasons, approval levels, and exit types with reasons.
        /// </summary>
        /// <param name="companyId">Optional company ID to filter exit types and reasons.</param>
        /// <returns>An object containing all offboarding-related constants and master data.</returns>
        [HttpGet("constants")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetConstants([FromQuery] Guid? companyId = null)
        {
            var exitTypesWithReasons = await _exitTypeService.GetExitTypesWithReasonsAsync(companyId);

            var constants = new
            {
                States = new
                {
                    Initiated = HRMS_Domain.Constants.OffboardConstants.StateInitiated,
                    Revoked = HRMS_Domain.Constants.OffboardConstants.StateRevoked,
                    ApprovalInProgress = HRMS_Domain.Constants.OffboardConstants.StateApprovalInProgress,
                    Approved = HRMS_Domain.Constants.OffboardConstants.StateApproved,
                    ClearancePending = HRMS_Domain.Constants.OffboardConstants.StateClearancePending,
                    ClearanceDone = HRMS_Domain.Constants.OffboardConstants.StateClearanceDone,
                    ExitInterviewPending = HRMS_Domain.Constants.OffboardConstants.StateExitInterviewPending,
                    ExitInterviewDone = HRMS_Domain.Constants.OffboardConstants.StateExitInterviewDone,
                    Completed = HRMS_Domain.Constants.OffboardConstants.StateCompleted,
                    Rejected = HRMS_Domain.Constants.OffboardConstants.StateRejected,
                    Terminated = HRMS_Domain.Constants.OffboardConstants.StateTerminated
                },
                Roles = new
                {
                    Manager = HRMS_Domain.Constants.OffboardConstants.RoleManager,
                    HR = HRMS_Domain.Constants.OffboardConstants.RoleHR
                },
                Decisions = new
                {
                    Pending = HRMS_Domain.Constants.OffboardConstants.DecisionPending,
                    Approved = HRMS_Domain.Constants.OffboardConstants.DecisionApproved,
                    Rejected = HRMS_Domain.Constants.OffboardConstants.DecisionRejected
                },
                ApprovalLevels = new
                {
                    Total = HRMS_Domain.Constants.OffboardConstants.TotalApprovalLevels,
                    Level1 = HRMS_Domain.Constants.OffboardConstants.ApprovalLevel1,
                    Level2 = HRMS_Domain.Constants.OffboardConstants.ApprovalLevel2
                },
                ClearanceStatuses = new
                {
                    Open = HRMS_Domain.Constants.OffboardConstants.ClearanceStatusOpen,
                    Completed = HRMS_Domain.Constants.OffboardConstants.ClearanceStatusCompleted
                },
                ExitTypesWithReasons = exitTypesWithReasons
            };

            return Ok(constants);
        }

        /// <summary>
        /// Retrieves all offboarding records, optionally filtered by employee ID and state.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingViewSelf</c>, <c>OffboardingManagement.OffboardingViewTeam</c>, or <c>OffboardingManagement.OffboardingViewCompany</c>
        /// </remarks>
        /// <param name="empId">Optional employee ID to filter results.</param>
        /// <param name="state">Optional state to filter results.</param>
        /// <returns>List of offboarding records.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeOffboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll([FromQuery] int? empId, [FromQuery] string? state, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
                return Forbid();

            var result = await _service.GetOffboardingsAsync(empId, state);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a specific offboarding record by its ID.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingViewSelf</c>, <c>OffboardingManagement.OffboardingViewTeam</c>, or <c>OffboardingManagement.OffboardingViewCompany</c>
        /// </remarks>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <returns>The offboarding record if found; otherwise, NotFound.</returns>
        [HttpGet("{offboardId}")]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetById(long offboardId, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
                return Forbid();

            var result = await _service.GetByIdAsync(offboardId);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Updates the offboarding details for an employee.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingManage</c>
        /// </remarks>
        /// <param name="request">The offboarding details to update, provided as an <see cref="EmployeeOffboardDto"/> object.</param>
        /// <returns>Action result of the updated offboarding details</returns>
        [HttpPut]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateOffboarding([FromBody] EmployeeOffboardDto request, CancellationToken ct)
        {
            var updatedBy = _user.UserIdInt();

            var canUpdate = await _user.HasPermissionAsync(updatedBy, PermissionConstants.OffboardingManagement.OffboardingManage, ct);
            if (!canUpdate)
                return Forbid();

            var result = await _service.UpdateOffboardingAsync(request, updatedBy);
            return result == null ? BadRequest("Could not update offboarding") : Ok(result);
        }

        /// <summary>
        /// Updates the employee's Last Working Day (LWD) for an offboarding record.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingManage</c>
        /// </remarks>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">Request containing the updated LWD.</param>
        /// <returns>The updated offboarding record.</returns>
        [HttpPut("{offboardId}/lwd")]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateLastWorkingDay(long offboardId, [FromBody] UpdateLastWorkingDayRequestDto request, CancellationToken ct)
        {
            var changedBy = _user.UserIdInt();

            var canUpdate = await _user.HasPermissionAsync(changedBy, PermissionConstants.OffboardingManagement.OffboardingManage, ct);
            if (!canUpdate)
                return Forbid();

            var result = await _service.UpdateLastWorkingDayAsync(offboardId, request.EmploymentEndDate, changedBy);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Revokes a resignation for a specific offboarding record and employee.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingRevoke</c> or <c>OffboardingManagement.OffboardingActionSelf</c>
        /// </remarks>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">Revoke request containing employee ID.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/revoke")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Revoke(long offboardId, [FromBody] RevokeResignationRequestDto request, CancellationToken ct)
        {
            if (request == null || request.EmpId <= 0 || offboardId <= 0)
                return BadRequest("Invalid revoke request");

            var userId = _user.UserIdInt();

            var canRevoke = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingRevoke, ct);
            var canActionSelf = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingActionSelf, ct);

            if (!canRevoke && !canActionSelf)
                return Forbid();

            var success = await _service.RevokeResignationAsync(offboardId, request.EmpId, request.Reason);
            return success ? Ok("Revoke Initiated") : BadRequest("Revoke not allowed");
        }

		/// <summary>
		/// Generates relieving letter for an offboarding record once the exit interview is completed.
		/// </summary>
		/// <remarks>
		/// Requires permission: <c>OffboardingManagement.OffboardingSendLetter</c>
		/// </remarks>
		/// <param name="offboardId">The offboarding record ID.</param>
		/// <returns>Relieving letter URL.</returns>
		[HttpPost("{offboardId}/relieving-letter")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		[ProducesResponseType(StatusCodes.Status403Forbidden)]
		public async Task<IActionResult> GenerateRelievingLetter(long offboardId, CancellationToken ct)
		{
			if (offboardId <= 0)
				return BadRequest("Invalid offboardId");

			var generatedBy = _user.UserIdInt();

			var canSendLetter = await _user.HasPermissionAsync(generatedBy, PermissionConstants.OffboardingManagement.OffboardingSendLetter, ct);
			if (!canSendLetter)
				return Forbid();

			try
			{
				var url = await _offboardingDocService.GenerateRelievingLetterAsync(offboardId, generatedBy);
				return Ok(new { message = "Relieving letter generated successfully.", relievingLetterUrl = url });
			}
			catch (KeyNotFoundException)
			{
				return NotFound();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(ex.Message);
			}
		}

		/// <summary>
		/// Sends an offboarding letter (system-generated or custom uploaded) to the employee.
		/// </summary>
		/// <remarks>
		/// Requires permission: <c>OffboardingManagement.OffboardingSendLetter</c>
		/// If uploading a custom file, also requires: <c>OffboardingManagement.OffboardingUploadLetter</c>
		/// </remarks>
		/// <param name="request">Payload containing offboardId, optional emailTo and optional fileBase64.</param>
		[HttpPost("letter/send")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		[ProducesResponseType(StatusCodes.Status403Forbidden)]
		public async Task<IActionResult> SendOffboardingLetter([FromBody] SendOffboardingLetterRequestDto request, CancellationToken ct)
		{
			if (request == null || request.OffboardId <= 0)
				return BadRequest("Invalid request");

			var userId = _user.UserIdInt();

			var canSendLetter = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingSendLetter, ct);
			if (!canSendLetter)
				return Forbid();

			// If uploading a custom file, also check upload permission
			if (!string.IsNullOrWhiteSpace(request.FileBase64))
			{
				var canUploadLetter = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingUploadLetter, ct);
				if (!canUploadLetter)
					return Forbid();
			}

			try
			{
				string url;
				if (!string.IsNullOrWhiteSpace(request.FileBase64))				
					url = await _offboardingDocService.UploadRelievingLetterAsync(request.OffboardId, request.FileBase64, request.FileName, userId);
				else
					url = await _offboardingDocService.GenerateRelievingLetterAsync(request.OffboardId, userId);

				var sent = await _offboardingEmailService.SendRelievingLetterAsync(request.OffboardId, url, request.EmailTo, userId);
				if (!sent)
					return BadRequest("Failed to send offboarding letter.");

				return Ok(new { message = "Offboarding letter sent successfully.", relievingLetterUrl = url });
			}
			catch (KeyNotFoundException)
			{
				return NotFound();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(ex.Message);
			}
			catch (ArgumentException ex)
			{
				return BadRequest(ex.Message);
			}
		}

        /// <summary>
        /// Regenerates relieving letter for an offboarding record, overriding any previously generated URL.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingSendLetter</c>
        /// </remarks>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <returns>Relieving letter URL.</returns>
        [HttpPost("{offboardId}/relieving-letter/regenerate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RegenerateRelievingLetter(long offboardId, CancellationToken ct)
        {
            if (offboardId <= 0)
                return BadRequest("Invalid offboardId");

            var regeneratedBy = _user.UserIdInt();

            var canSendLetter = await _user.HasPermissionAsync(regeneratedBy, PermissionConstants.OffboardingManagement.OffboardingSendLetter, ct);
            if (!canSendLetter)
                return Forbid();

            try
            {
                var url = await _offboardingDocService.RegenerateRelievingLetterAsync(offboardId, regeneratedBy);
                return Ok(new { message = "Relieving letter regenerated successfully.", relievingLetterUrl = url });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Retrieves offboarding info summary including employee details, reporting manager, relieving countdown, and clearance progress.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <returns>Offboarding info summary for the details page header.</returns>
        [HttpGet("{offboardId}/info")]
        [ProducesResponseType(typeof(OffboardingInfoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetOffboardingInfo(long offboardId)
        {
            var result = await _service.GetOffboardingInfoAsync(offboardId);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Retrieves the process timeline for an offboarding record showing all workflow steps and their status.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <returns>Timeline response with all process steps, their status, and when they occurred.</returns>
        [HttpGet("{offboardId}/process-timeline")]
        [ProducesResponseType(typeof(OffboardingTimelineResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetProcessTimeline(long offboardId)
        {
            var result = await _service.GetProcessTimelineAsync(offboardId);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Retrieves full resignation details for the details page: offboard record, approvals, clearances and exit interview responses.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        [HttpGet("{offboardId}/details")]
        [ProducesResponseType(typeof(ResignationDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetResignationDetails(long offboardId)
        {
            if (offboardId <= 0)
                return BadRequest("Invalid offboardId");

            var details = await _service.GetResignationDetailsAsync(offboardId);
            return details == null ? NotFound() : Ok(details);
        }

        /// <summary>
        /// Initiates a termination request for an employee (HR/Admin only).
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingTerminate</c>
        /// </remarks>
        /// <param name="request">The termination request details.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("terminate")]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> InitiateTermination([FromBody] InitiateTerminationRequestDto request, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canTerminate = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingTerminate, ct);
            if (!canTerminate)
                return Forbid();

            var result = await _service.InitiateTerminationAsync(request, userId);
            return result == null ? BadRequest("Could not initiate termination") : Ok(result);
        }

        /// <summary>
        /// Retrieves the termination history (all offboarding records with ExitTypeId = 2).
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingHistoryView</c>
        /// </remarks>
        [HttpGet("termination-history")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeOffboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ViewTerminationHistory(CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canViewHistory = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingHistoryView, ct);
            if (!canViewHistory)
                return Forbid();

            var result = await _service.GetTerminationHistoryAsync();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves all offboarding records, optionally filtered by employee ID, offboarding status, exit type, company, and paginated.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingHistoryView</c>
        /// </remarks>
        /// <param name="filter">Filter and pagination parameters in the request body.</param>
        /// <returns>Paged list of offboarding records.</returns>
        [HttpPost("history")]
        [ProducesResponseType(typeof(PagedResult<EmployeeOffboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetOffboardingHistory([FromBody] EmployeeOffboardHistoryFilterDto filter, CancellationToken ct)
        {
            var userId = _user.UserIdInt();

            var canViewHistory = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingHistoryView, ct);
            if (!canViewHistory)
                return Forbid();

            var result = await _service.GetOffboardingsHistoryAsync(filter);
            return Ok(result);
        }
    }
}
