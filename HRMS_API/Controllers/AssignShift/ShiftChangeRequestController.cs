using HRMS_Application.Interfaces;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftChangeRequestController : ControllerBase
    {
        private readonly IShiftChangeRequestService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public ShiftChangeRequestController(
            IShiftChangeRequestService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissionSettings)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissionSettings?.Value ?? throw new ArgumentNullException(nameof(permissionSettings));
        }

        [HttpPost("request")]
        public async Task<ActionResult<ShiftChangeResponseDto>> RequestShiftChange(
            [FromBody] ShiftChangeRequestDto dto,
            CancellationToken cancellationToken)
        {
            if (dto == null)
                return BadRequest("Request body is empty.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            var response = await _service.RequestShiftChangeAsync(dto, userId, cancellationToken);
            return Ok(response);
        }

        [HttpPost("approve/{requestId}")]
        public async Task<IActionResult> ApproveShiftChange(
         int requestId,
         [FromBody] ShiftChangeActionDto dto,
         CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            var isHR = await _user.HasPermissionAsync(managerId, _permissions.UserManagement.ManageHr, cancellationToken);
            if (!isHR)
                return Forbid("You do not have permission to approve shift changes.");

            await _service.ApproveShiftChangeAsync(requestId, managerId, dto.Remarks, cancellationToken);
            return Ok("Shift change approved.");
        }


        [HttpPost("reject/{requestId}")]
        public async Task<IActionResult> RejectShiftChange(
            int requestId,
            [FromBody] string remarks,
            CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            var isHR = await _user.HasPermissionAsync(managerId, _permissions.UserManagement.ManageHr, cancellationToken);
            if (!isHR)
                return Forbid("You do not have permission to reject shift changes.");

            await _service.RejectShiftChangeAsync(requestId, managerId, remarks, cancellationToken);
            return Ok("Shift change rejected.");
        }

        [HttpGet("myrequests")]
        public async Task<ActionResult<IEnumerable<ShiftChangeResponseDto>>> GetMyRequests(CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            var requests = await _service.GetUserRequestsAsync(userId, cancellationToken);
            return Ok(requests);
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<ShiftChangeResponseDto>>> GetPendingRequests(CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            var isHR = await _user.HasPermissionAsync(managerId, _permissions.UserManagement.ManageHr, cancellationToken);
            if (!isHR)
                return Forbid("You do not have permission to view pending requests.");

            var requests = await _service.GetManagerPendingRequestsAsync(managerId, cancellationToken);
            return Ok(requests);
        }
    }
}
