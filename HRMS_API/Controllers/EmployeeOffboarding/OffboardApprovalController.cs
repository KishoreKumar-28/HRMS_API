using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public sealed class OffboardApprovalController : ControllerBase
    {
        private readonly IOffboardApprovalService _approvalService;
        private readonly CurrentUserAccessor _user;

        public OffboardApprovalController(IOffboardApprovalService approvalService, CurrentUserAccessor user)
        {
            _approvalService = approvalService ?? throw new ArgumentNullException(nameof(approvalService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        [HttpGet("{offboardId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetApprovals(long offboardId, [FromQuery] ApprovalsQuery query)
        {
            var userId = _user.UserIdInt();
            var result = await _approvalService.GetApprovalsAsync(offboardId, query);
            return result != null ? Ok(result) : BadRequest("Approval retrieval failed");
        }

        [HttpPost("{offboardId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Approve(long offboardId, [FromBody] ApprovalRequestDto request)
        {
            var userId = _user.UserIdInt();
            var success = await _approvalService.SubmitApprovalAsync(offboardId, request, userId);
            return success ? Ok() : BadRequest("Approval failed");
        }
    }
}
