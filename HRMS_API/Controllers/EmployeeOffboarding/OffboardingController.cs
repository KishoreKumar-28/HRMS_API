using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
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
        private readonly IOffboardApprovalService _approvalService;
        private readonly IOffboardExitTypeService _exitTypeService;
        private readonly IExitInterviewQuestionService _exitInterviewQuestionService;
        private readonly IExitInterviewResponseService _exitInterviewResponseService;
        private readonly IOffboardingDocService _offboardingDocService;
        private readonly IOffboardingEmailService _offboardingEmailService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="OffboardingController"/> class.
        /// </summary>
        /// <param name="service">Service for employee offboarding operations.</param>
        /// <param name="approvalService">Service for offboarding approval operations.</param>
        /// <param name="exitTypeService">Service for offboard exit type operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public OffboardingController(
            IOffboardService service,
            IOffboardApprovalService approvalService,
            IOffboardExitTypeService exitTypeService,
            IExitInterviewQuestionService exitInterviewQuestionService,
            IExitInterviewResponseService exitInterviewResponseService,
            IOffboardingDocService offboardingDocService,
            IOffboardingEmailService offboardingEmailService,
            CurrentUserAccessor user)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _approvalService = approvalService ?? throw new ArgumentNullException(nameof(approvalService));
            _exitTypeService = exitTypeService ?? throw new ArgumentNullException(nameof(exitTypeService));
            _exitInterviewQuestionService = exitInterviewQuestionService ?? throw new ArgumentNullException(nameof(exitInterviewQuestionService));
            _exitInterviewResponseService = exitInterviewResponseService ?? throw new ArgumentNullException(nameof(exitInterviewResponseService));
            _offboardingDocService = offboardingDocService ?? throw new ArgumentNullException(nameof(offboardingDocService));
            _offboardingEmailService = offboardingEmailService ?? throw new ArgumentNullException(nameof(offboardingEmailService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Initiates a resignation request for an employee.
        /// </summary>
        /// <param name="request">The resignation request details.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Initiate([FromBody] InitiateResignationRequestDto request)
        {
            var createdBy = _user.UserIdInt();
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
                    Rejected = HRMS_Domain.Constants.OffboardConstants.StateRejected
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
                ResignationReasons = new[]
                {
                    HRMS_Domain.Constants.OffboardConstants.ResignationReasonBetterOpportunity,
                    HRMS_Domain.Constants.OffboardConstants.ResignationReasonPersonalReasons,
                    HRMS_Domain.Constants.OffboardConstants.ResignationReasonCareerChange,
                    HRMS_Domain.Constants.OffboardConstants.ResignationReasonRelocation,
                    HRMS_Domain.Constants.OffboardConstants.ResignationReasonHealthReasons,
                    HRMS_Domain.Constants.OffboardConstants.ResignationReasonFurtherStudies,
                    HRMS_Domain.Constants.OffboardConstants.ResignationReasonOther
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
        /// <param name="empId">Optional employee ID to filter results.</param>
        /// <param name="state">Optional state to filter results.</param>
        /// <returns>List of offboarding records.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeOffboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll([FromQuery] int? empId, [FromQuery] string? state)
        {
            var result = await _service.GetOffboardingsAsync(empId, state);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a specific offboarding record by its ID.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <returns>The offboarding record if found; otherwise, NotFound.</returns>
        [HttpGet("{offboardId}")]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetById(long offboardId)
        {
            var result = await _service.GetByIdAsync(offboardId);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Get Approvals for an offboarding request.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="query">Approvals Query parameters.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpGet("{offboardId}/approvals")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetApprovals(long offboardId, [FromQuery] ApprovalsQuery query)
        {
            var userId = _user.UserIdInt();
            var result = await _approvalService.GetApprovalsAsync(offboardId, query);
            return result != null ? Ok(result) : BadRequest("Approval retrieval failed");
        }

        /// <summary>
        /// Approves or rejects an offboarding request.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">Approval request details.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/approvals")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Approve(long offboardId, [FromBody] ApprovalRequestDto request)
        {
            var userId = _user.UserIdInt();
            var success = await _approvalService.SubmitApprovalAsync(offboardId, request, userId);
            return success ? Ok() : BadRequest("Approval failed");
        }

        [Obsolete("This endpoint is deprecated. Use the new exit interview endpoint instead.")]
        /// <summary>
        /// Submits exit interview remarks for an employee's offboarding.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">Exit interview request containing HR user ID and remarks.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/exit-interview")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ExitInterview(long offboardId, [FromBody] ExitInterviewRequestDto request)
        {
            if (request == null || request.HrUserId <= 0 || string.IsNullOrWhiteSpace(request.Remarks))
                return BadRequest("Invalid exit interview request");
            var success = await _service.SubmitExitInterviewAsync(offboardId, request.Remarks, request.HrUserId);
            return success ? Ok() : BadRequest("Exit interview failed");
        }

        /// <summary>
        /// Updates the offboarding details for an employee.
        /// </summary>
        /// <param name="request">The offboarding details to update, provided as an <see cref="EmployeeOffboardDto"/> object.</param>
        /// <returns>Action result of the updated offboarding details</returns>
        [HttpPut]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateOffboarding([FromBody] EmployeeOffboardDto request)
        {
            var updatedBy = _user.UserIdInt();
            var result = await _service.UpdateOffboardingAsync(request, updatedBy);
            return result == null ? BadRequest("Could not update offboarding") : Ok(result);
        }

        /// <summary>
        /// Updates the employee's Last Working Day (LWD) for an offboarding record.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">Request containing the updated LWD.</param>
        /// <returns>The updated offboarding record.</returns>
        [HttpPut("{offboardId}/lwd")]
        [ProducesResponseType(typeof(EmployeeOffboardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateLastWorkingDay(long offboardId, [FromBody] UpdateLastWorkingDayRequestDto request)
        {

            var changedBy = _user.UserIdInt();
            var result = await _service.UpdateLastWorkingDayAsync(offboardId, request.EmploymentEndDate, changedBy);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Withdraws a resignation for a specific offboarding record and employee.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">Withdraw request containing employee ID.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/withdraw")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Withdraw(long offboardId, [FromBody] WithdrawResignationRequestDto request)
        {
            if (request == null || request.EmpId <= 0)
                return BadRequest("Invalid withdraw request");
            var success = await _service.WithdrawResignationAsync(offboardId, request.EmpId);
            return success ? Ok() : BadRequest("Withdraw not allowed");
        }


        /// <summary>
        /// Retrieves exit interview questions (optionally filtered by companyId).
        /// </summary>
        /// <param name="companyId">Optional company ID to filter questions (includes global questions).</param>
        /// <returns>List of exit interview questions.</returns>
        [HttpGet("exit-interview/questions")]
        [ProducesResponseType(typeof(IEnumerable<ExitInterviewQuestionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetExitInterviewQuestions([FromQuery] Guid? companyId = null)
        {
            var result = await _exitInterviewQuestionService.GetAllAsync(companyId);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves exit interview responses for a specific offboarding record.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <returns>List of exit interview responses.</returns>
        [HttpGet("{offboardId}/exit-interview/responses")]
        [ProducesResponseType(typeof(IEnumerable<ExitInterviewResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetExitInterviewResponses(long offboardId)
        {
            var result = (await _exitInterviewResponseService.GetByOffboardIdAsync(offboardId)).ToList();
            return result.Count == 0 ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Retrieves exit interview responses for a specific employee.
        /// </summary>
        /// <param name="empId">Employee ID.</param>
        /// <returns>List of exit interview responses.</returns>
        [HttpGet("exit-interview/responses")]
        [ProducesResponseType(typeof(IEnumerable<ExitInterviewResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetExitInterviewResponsesByEmp([FromQuery] int empId)
        {
            if(empId <= 0)
            {
                empId = _user.UserIdInt();
                if(empId <= 0)
                    return BadRequest("Invalid empId");
            }
            var result = (await _exitInterviewResponseService.GetByEmpIdAsync(empId)).ToList();
            return result.Count == 0 ? NotFound() : Ok(result);
        }

		/// <summary>
		/// Saves exit interview responses for an offboarding record.
		/// </summary>
		/// <param name="request">Payload containing offboardId, empId and responses.</param>
		/// <returns>Action result indicating success or failure.</returns>
		[HttpPost("exit-interview/responses/submit")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		public async Task<IActionResult> SaveExitInterviewResponses([FromBody] SaveExitInterviewResponsesRequestDto request)
		{
			if (request == null)
				return BadRequest("Invalid request");

			var createdBy = _user.UserIdInt();
			var message = await _exitInterviewResponseService.SaveAsync(request, createdBy);
			return Ok(new
			{
				message
			});
		}

		/// <summary>
		/// Generates relieving letter for an offboarding record once the exit interview is completed.
		/// </summary>
		/// <param name="offboardId">The offboarding record ID.</param>
		/// <returns>Relieving letter URL.</returns>
		[HttpPost("{offboardId}/relieving-letter")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		public async Task<IActionResult> GenerateRelievingLetter(long offboardId)
		{
			if (offboardId <= 0)
				return BadRequest("Invalid offboardId");

			try
			{
				var generatedBy = _user.UserIdInt();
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
		/// <param name="request">Payload containing offboardId, optional emailTo and optional fileBase64.</param>
		[HttpPost("letter/send")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		public async Task<IActionResult> SendOffboardingLetter([FromBody] SendOffboardingLetterRequestDto request)
		{
			if (request == null || request.OffboardId <= 0)
				return BadRequest("Invalid request");

			var userId = _user.UserIdInt();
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
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <returns>Relieving letter URL.</returns>
        [HttpPost("{offboardId}/relieving-letter/regenerate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RegenerateRelievingLetter(long offboardId)
        {
            if (offboardId <= 0)
                return BadRequest("Invalid offboardId");

            try
            {
                var regeneratedBy = _user.UserIdInt();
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
    }
}
