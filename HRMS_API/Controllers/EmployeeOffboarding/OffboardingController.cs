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
        /// Withdraws a resignation for a specific offboarding record and employee.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="empId">The employee ID.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/withdraw")]
        public async Task<IActionResult> Withdraw(long offboardId, [FromQuery] int empId)
        {
            var success = await _service.WithdrawResignationAsync(offboardId, empId);
            return success ? Ok() : BadRequest("Withdraw not allowed");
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
        /// <param name="hrUserId">The HR user ID submitting the remarks.</param>
        /// <param name="remarks">Exit interview remarks.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/exit-interview")]
        public async Task<IActionResult> ExitInterview(long offboardId, [FromQuery] int hrUserId, [FromBody] string remarks)
        {
            var success = await _service.SubmitExitInterviewAsync(offboardId, remarks, hrUserId);
            return success ? Ok() : BadRequest("Exit interview failed");
        }

        /// <summary>
        /// Sends a relieving letter to the employee for a specific offboarding record.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="hrUserId">The HR user ID sending the letter.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/relieving-letter")]
        public async Task<IActionResult> SendRelievingLetter(long offboardId, [FromQuery] int hrUserId)
        {
            var success = await _service.SendRelievingLetterAsync(offboardId, hrUserId);
            return success ? Ok() : BadRequest("Relieving letter failed");
        }

        /// <summary>
        /// Force completes the offboarding process for an employee.
        /// </summary>
        /// <param name="offboardId">The offboarding record ID.</param>
        /// <param name="adminUserId">The admin user ID performing the force completion.</param>
        /// <returns>Action result indicating success or failure.</returns>
        [HttpPost("{offboardId}/force-complete")]
        public async Task<IActionResult> ForceComplete(long offboardId, [FromQuery] int adminUserId)
        {
            var success = await _service.ForceCompleteAsync(offboardId, adminUserId);
            return success ? Ok() : BadRequest("Force complete failed");
        }
    }
}
