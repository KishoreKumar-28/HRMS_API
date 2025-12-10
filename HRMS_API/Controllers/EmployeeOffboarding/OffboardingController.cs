using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// Controller for managing Employee Offboarding Period.
    /// Provides endpoints to manage offboarding employees, including initiation, approval, withdrawal, finalization,
    /// exit interview submission, relieving letter dispatch, and force completion of offboarding processes.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OffboardingController : ControllerBase
    {
        private readonly IOffboardService _service;
        private readonly IOffboardApprovalService _approvalService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="OffboardingController"/> class.
        /// </summary>
        /// <param name="service">Service for employee offboarding operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public OffboardingController(IOffboardService service, IOffboardApprovalService approvalService, CurrentUserAccessor user)
        {
            _service = service;
            _approvalService = approvalService;
            _user = user;
        }

        /// <summary>
        /// Initiates a resignation request for an employee.
        /// </summary>
        /// <param name="request">The resignation request details.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost]
        public async Task<IActionResult> Initiate([FromBody] InitiateResignationRequestDto request)
        {
            var createdBy = _user.UserIdInt();
            var result = await _service.InitiateResignationAsync(request, createdBy);
            return result == null ? BadRequest("Could not initiate resignation") : Ok(result);
        }

        /// <summary>
        /// Retrieves offboarding constants including states, roles, decisions, and resignation reasons.
        /// </summary>
        /// <returns>An object containing all offboarding-related constants.</returns>
        [HttpGet("constants")]
        public IActionResult GetConstants()
        {
            var constants = new
            {
                States = new
                {
                    Initiated = HRMS_Domain.Constants.OffboardConstants.StateInitiated,
                    Withdrawn = HRMS_Domain.Constants.OffboardConstants.StateWithdrawn,
                    UnderApproval = HRMS_Domain.Constants.OffboardConstants.StateUnderApproval,
                    Approved = HRMS_Domain.Constants.OffboardConstants.StateApproved,
                    InProgress = HRMS_Domain.Constants.OffboardConstants.StateInProgress,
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
                }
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
        public async Task<IActionResult> GetById(long offboardId)
        {
            var result = await _service.GetByIdAsync(offboardId);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Creates Approval Workflow.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="workflowDto">The offboarding workflow DTO.</param>
        /// <returns>Creates a Offboarding Approval Workflow; otherwise, Fails to create a workflow.</returns>
        [HttpPost("{offboardId}/create-approval-workflow")]
        public async Task<IActionResult> CreateApprovalWorkflow(long offboardId, [FromBody] ApprovalWorkflowDto workflowDto)
        {
            var user = _user.UserIdInt();
            var result = await _approvalService.CreateApprovalWorkflowAsync(offboardId, workflowDto.ReportingManagerId, workflowDto.HrId, user);
            return result ? Ok() : BadRequest("Workflow creation failed");
        }

        /// <summary>
        /// Get Approvals for an offboarding request.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="query">Approvals Query parameters.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpGet("{offboardId}/approvals")]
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
        public async Task<IActionResult> Approve(long offboardId, [FromBody] ApprovalRequestDto request)
        {
            var userId = _user.UserIdInt();
            var success = await _approvalService.SubmitApprovalAsync(offboardId, request, userId);
            return success ? Ok() : BadRequest("Approval failed");
        }

        /// <summary>
        /// Submits exit interview remarks for an employee's offboarding.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">Exit interview request containing HR user ID and remarks.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/exit-interview")]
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
        public async Task<IActionResult> UpdateOffboarding([FromBody] EmployeeOffboardDto request)
        {
            var updatedBy = _user.UserIdInt();
            var result = await _service.UpdateOffboardingAsync(request, updatedBy);
            return result == null ? BadRequest("Could not update offboarding") : Ok(result);
        }

        /// <summary>
        /// Withdraws a resignation for a specific offboarding record and employee.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="request">Withdraw request containing employee ID.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/withdraw")]
        public async Task<IActionResult> Withdraw(long offboardId, [FromBody] WithdrawResignationRequestDto request)
        {
            if (request == null || request.EmpId <= 0)
                return BadRequest("Invalid withdraw request");
            var success = await _service.WithdrawResignationAsync(offboardId, request.EmpId);
            return success ? Ok() : BadRequest("Withdraw not allowed");
        }
    }
}
