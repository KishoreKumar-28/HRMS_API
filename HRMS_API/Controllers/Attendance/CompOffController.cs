using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Attendance
{

    /// <summary>  
    /// Controller for managing Comp-Off operations.  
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
        /// Retrieves a paginated list of the current user's Comp-Off requests.  
        /// </summary>  
        /// <param name="search">Optional search term to filter the results.</param>  
        /// <param name="status">Optional status to filter the results.</param>  
        /// <param name="page">The page number to retrieve. Defaults to 1.</param>  
        /// <param name="pageSize">The number of items per page. Defaults to 10.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>A paginated list of the current user's Comp-Off requests.</returns>  
        [HttpGet("my")]
        public async Task<IActionResult> GetMyCompOffs(
                   [FromQuery] string? search,
                   [FromQuery] string? status,
                   [FromQuery] int page = 1,
                   [FromQuery] int pageSize = 10,
                   CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();

            var filter = new CompOffFilterDto
            {
                Search = search,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var result = await _svc.GetMyCompOffsAsync(uid, filter, ct);
            return Ok(result);
        }

        /// <summary>  
        /// Retrieves a paginated list of Comp-Off requests pending for approval.  
        /// </summary>  
        /// <param name="search">Optional search term to filter the results.</param>  
        /// <param name="status">Optional status to filter the results.</param>  
        /// <param name="page">The page number to retrieve. Defaults to 1.</param>  
        /// <param name="pageSize">The number of items per page. Defaults to 10.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>A paginated list of pending Comp-Off requests.</returns>  
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingForApproval(
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var reviewerId = _me.UserIdInt();

            var filter = new CompOffFilterDto
            {
                Search = search,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var result = await _svc.GetPendingApprovalsPagedAsync(reviewerId, filter, ct);
            return Ok(result);
        }

        /// <summary>  
        /// Reviews a Comp-Off request.  
        /// </summary>  
        /// <param name="dto">The data transfer object containing review details.</param>  
        /// <param name="ct">Cancellation token to cancel the operation.</param>  
        /// <returns>A response indicating the result of the review operation.</returns>  
        [HttpPost("review")]
        public async Task<IActionResult> Review([FromBody] CompOffReviewDto dto, CancellationToken ct)
        {
            var reviewer = _me.UserIdInt();
            await _svc.ReviewAsync(dto, reviewer, ct);
            return Ok(new { message = "Comp-Off review processed successfully." });
        }
    }
}
