using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Talent_Acquistion
{
    [Route("api/hr-allocation")]
    [ApiController]
    public class HRAllocationController : ControllerBase
    {
        private readonly IHRAllocationService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public HRAllocationController(IHRAllocationService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllocations(
      int? allocationId = null,
      int? mrfId = null,
      int? allocatedTo = null,
      bool? isActive = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (_user.CompanyId() == Guid.Empty)
                return Unauthorized("Invalid or missing Company ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.Allocation, ct))
                throw new SecurityException("You do not have permission.");

            short? branchId = (short?)_user.BranchId();

            var result = await _service.GetAllocationListAsync(
                _user.CompanyId(), branchId, pageNo, pageSize, allocationId, mrfId, allocatedTo, isActive, searchText, ct); 

            return Ok(result);
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] HrallocationInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user information in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFAssign, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.CreateAllocationAsync(dto, loggedInUserId, ct);
            return result ? Ok("HR Allocation created successfully.") : StatusCode(500, "Failed to create HR Allocation.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] HrallocationInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user information in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFReAssign, ct))
                throw new SecurityException("You do not have permission.");
            var result = await _service.UpdateAllocationAsync(dto, loggedInUserId, ct);
            return result ? Ok("HR Allocation updated successfully.") : StatusCode(500, "Failed to update HR Allocation.");
        }

        [HttpDelete("delete/{allocationId}")]
        public async Task<IActionResult> Delete(int allocationId, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user information in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFAssign, ct))
                throw new SecurityException("You do not have permission.");
            var result = await _service.DeleteAllocationAsync(allocationId, loggedInUserId, ct);
            return result ? Ok("HR Allocation deleted successfully.") : StatusCode(500, "Failed to delete HR Allocation.");
        }
        [HttpGet("my-allocations")]
        public async Task<IActionResult> GetAllocationsForUser(
         int? allocationId = null,
         int pageNo = 1,
         int pageSize = 10,
         string? searchText = null,
         CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user information in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.AllocationSelf, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.GetAllocationsForUserAsync(
                loggedInUserId,
                allocationId,
                pageNo,
                pageSize,
                searchText,
                ct
            );

            if (!result.Items.Any())
                return NotFound("No allocations found for the logged-in user.");

            return Ok(result);
        }




    }
}
