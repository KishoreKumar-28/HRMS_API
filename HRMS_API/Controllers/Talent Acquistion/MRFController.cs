

using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.MRF
{
    [Route("api/[controller]")]
    [ApiController]
    public class MrfMasterController : ControllerBase
    {
        private readonly IMRFService _service;
        private readonly CurrentUserAccessor _user;

        public MrfMasterController(IMRFService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }
        [HttpGet("list")]
        public async Task<IActionResult> GetMrfMasters(
     CancellationToken ct, int? mrfId = null, bool? isActive = null, int pageNo = 1, int pageSize = 10)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.GetMrfMastersAsync(mrfId, isActive, pageNo, pageSize, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] MrfMasterInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.CreateMrfMasterAsync(dto, loggedInUserId, ct);
            return result ? Ok("MRF created successfully.") : StatusCode(500, "Failed to create MRF.");
        }
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateMrfMasterInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.UpdateMrfMasterAsync(dto, loggedInUserId, ct);
            return result ? Ok("MRF updated successfully.") : StatusCode(500, "Failed to update MRF.");
        }
        [HttpDelete("delete/{mrfId}")]
        public async Task<IActionResult> Delete(int mrfId, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.DeleteMrfMasterAsync(mrfId, loggedInUserId, ct);
            return result ? Ok("MRF deleted successfully.") : StatusCode(500, "Failed to delete MRF.");
        }

    [Authorize (Policy="mrf.approve")]
        [HttpPost("approve/{mrfId}")]
        public async Task<IActionResult> ApproveMrf(int mrfId, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _service.UpdateMrfStatusAsync(mrfId, true, loggedInUserId, ct);
            return Ok(new { Message = "MRF approved successfully." });
        }
        [Authorize(Policy = "mrf.reject")]
        [HttpPost("reject/{mrfId}")]
        public async Task<IActionResult> RejectMrf(int mrfId, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _service.UpdateMrfStatusAsync(mrfId, false, loggedInUserId, ct);
            return Ok(new { Message = "MRF rejected successfully." });
        }
        [HttpGet("approved/hrvp")]
        public async Task<IActionResult> GetApprovedByHrvpAndCeo(CancellationToken ct = default)
        {
            var result = await _service.GetApprovedMrfByHrvpAndCeoAsync(ct);

            if (!result.Any())
                return NotFound("No MRFs approved by both HRVP and CEO.");

            return Ok(result);
        }
        [HttpGet("approved-mrf-ceo")]
        public async Task<IActionResult> GetApprovedMrfByCeo(CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.GetApprovedMrfByCeoAsync(ct);
            return Ok(result);
        }

    }
}
