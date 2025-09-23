using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Talent_Acquistion
{
    [Route("api/hr-allocation")]
    [ApiController]
    public class HRAllocationController : ControllerBase
    {
        private readonly IHRAllocationService _service;
        private readonly CurrentUserAccessor _user;

        public HRAllocationController(IHRAllocationService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllocations(
            int? mrfId = null,
            int? allocatedTo = null,
            bool? isActive = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default)
        {
            var result = await _service.GetAllocationListAsync(pageNo, pageSize, mrfId, allocatedTo, isActive, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] HrallocationInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user information in token.");

            var result = await _service.CreateAllocationAsync(dto, loggedInUserId, ct);
            return result ? Ok("HR Allocation created successfully.") : StatusCode(500, "Failed to create HR Allocation.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] HrallocationInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user information in token.");

            var result = await _service.UpdateAllocationAsync(dto, loggedInUserId, ct);
            return result ? Ok("HR Allocation updated successfully.") : StatusCode(500, "Failed to update HR Allocation.");
        }

        [HttpDelete("delete/{allocationId}")]
        public async Task<IActionResult> Delete(int allocationId, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user information in token.");

            var result = await _service.DeleteAllocationAsync(allocationId, loggedInUserId, ct);
            return result ? Ok("HR Allocation deleted successfully.") : StatusCode(500, "Failed to delete HR Allocation.");
        }
        [HttpGet("my-allocations")]
        public async Task<IActionResult> GetAllocationsForUser(
      int pageNo = 1, int pageSize = 10, string? searchText = null, CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user information in token.");

            var result = await _service.GetAllocationsForUserAsync(loggedInUserId, pageNo, pageSize, searchText, ct);

            if (!result.Items.Any())
                return NotFound("No allocations found for the logged-in user");

            return Ok(result);
        }



    }
}
