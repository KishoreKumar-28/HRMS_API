using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Attendance
{
    /// <summary>
    /// Controller for managing <b>Compensatory Off (Comp-Off)</b> records.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/attendance/compoff")]
    public sealed class CompOffController : ControllerBase
    {
        private readonly ICompOffService _svc;
        private readonly CurrentUserAccessor _me;
        /// <summary>  
        /// Initializes a new instance of the <see cref="CompOffController"/> class.  
        /// </summary>  
        /// <param name="svc">The service for handling Comp-Off operations.</param>  
        /// <param name="me">The accessor for the current user.</param>  

        public CompOffController(ICompOffService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>
        /// Lists all Comp-Off records for the logged-in user.
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyCompOffs(CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var list = await _svc.GetByUserAsync(uid, ct);
            return Ok(list);
        }

        /// <summary>
        /// Lists all pending Comp-Off requests awaiting manager approval.
        /// </summary>
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingForApproval(CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var list = await _svc.GetPendingApprovalsAsync(uid, ct);
            return Ok(list);
        }

        /// <summary>
        /// Approves or rejects a Comp-Off request.
        /// </summary>
        [HttpPost("review")]
        public async Task<IActionResult> Review([FromBody] CompOffReviewDto dto, CancellationToken ct)
        {
            var reviewer = _me.UserIdInt();
            await _svc.ReviewAsync(dto, reviewer, ct);
            return Ok(new { message = "Comp-Off review processed successfully." });
        }
    }
}
