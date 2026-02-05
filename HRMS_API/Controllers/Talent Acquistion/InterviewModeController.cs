using HRMS_Application.Interfaces.TalentAcquisition;

using HRMS_Application.Services.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_WebAPI.Controllers.TalentAcquisition
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InterviewModeController : ControllerBase
    {
        private readonly InterviewModeData _interviewModeService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public InterviewModeController(
            InterviewModeData service,
            CurrentUserAccessor user,
             IOptions<PermissionSettings> options)
        {
            _interviewModeService = service;
            _user = user;
            _options = options.Value;
        }

        
        [Authorize]
        [HttpGet("interview-modes")]
        public async Task<IActionResult> GetInterviewModes(
      int? id, string? name, bool? isActive = true,
      int? pageNo = 1, int? pageSize = 10,
      string? sortOrder = "asc",
      CancellationToken ct = default)
        {
            int userId = int.Parse(_user.UserId);

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");
            var result = await _interviewModeService.GetInterviewModesAsync(
                id, name, isActive, pageNo, pageSize, sortOrder, ct);

            return Ok(result);
        }

        [HttpPost("interview-modes")]
        public async Task<IActionResult> AddInterviewMode([FromQuery] string name, CancellationToken ct)
        {
            int userId = int.Parse(_user.UserId);
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");
            await _interviewModeService.AddInterviewModeAsync(name, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("interview-modes")]
        public async Task<IActionResult> UpdateInterviewMode(
            [FromQuery] int id, [FromQuery] string name, CancellationToken ct)
        {
            int userId = int.Parse(_user.UserId);
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");
            var updated = await _interviewModeService.UpdateInterviewModeAsync(id, name, userId, ct);
            return updated ? Ok("Updated successfully.") : NotFound("Interview Mode not found.");
        }

        [HttpDelete("interview-modes")]
        public async Task<IActionResult> DeleteInterviewMode(
        [FromQuery] int id,
        [FromQuery] string reason, 
        CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.CandidateDelete, ct))
                throw new SecurityException("You do not have permission.");

            var deleted = await _interviewModeService.DeleteInterviewModeAsync(id, userId, reason, ct);

            return deleted ? NoContent() : NotFound("Interview Mode not found.");
        }


    }
}
