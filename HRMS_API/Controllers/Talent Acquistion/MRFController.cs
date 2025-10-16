

using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.ComponentModel.Design;
using System.Security;

namespace HRMS_API.Controllers.MRF
{
    [Route("api/[controller]")]
    [ApiController]
    public class MrfMasterController : ControllerBase
    {
        private readonly IMRFService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public MrfMasterController(IMRFService service, CurrentUserAccessor user,IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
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
        [HttpPost("status/update")]
        public async Task<IActionResult> UpdateMrfStatus([FromQuery] int mrfId, [FromQuery] int statusId, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, _options.MRFPermissions.MRFManage, ct))
                throw new SecurityException("You do not have permission.");

            await _service.UpdateMrfStatusAsync(mrfId, statusId, loggedInUserId, ct);

            return Ok(new { Message = $"MRF {mrfId} updated with status {statusId} successfully." });
        }
        //[HttpGet("approved/hrmanager")]
        //public async Task<IActionResult> GetApprovedByHrvpAndCeo(
        // [FromQuery] int? mrfId,
        // [FromQuery] int? statusId,
        // [FromQuery] int pageNo = 1,
        // [FromQuery] int pageSize = 10,
        // CancellationToken ct = default)
        //{
        //    if (_user.CompanyId() == Guid.Empty)
        //        return Unauthorized("Invalid or missing Company ID in token.");

        //    if (!int.TryParse(_user.UserId, out int loggedInUserId))
        //        return Unauthorized("Invalid or missing User ID in token.");

        //    if (!await _user.HasPermissionAsync(loggedInUserId, _options.MRFPermissions.MRFViewHR, ct))
        //        throw new SecurityException("You do not have permission.");

        //    var result = await _service.GetAllMrfsWithHrvpAndCeoStatusAsync(
        //        _user.CompanyId(),
        //        (short?)_user.BranchId(),
        //        mrfId,
        //        statusId,
        //        pageNo,
        //        pageSize,
        //        ct
        //    );

        //    if (!result.Items.Any())
        //        return NotFound("No MRFs found.");

        //    return Ok(result);
        //}



        //[HttpGet("approved-mrf-ceo")]
        //public async Task<IActionResult> GetApprovedMrfByCeo(
        //[FromQuery] int? mrfId,
        //[FromQuery] int? statusId,
        //[FromQuery] int pageNo = 1,
        //[FromQuery] int pageSize = 10,
        //CancellationToken ct = default)
        //{
        //    if (!int.TryParse(_user.UserId, out int loggedInUserId))
        //        return Unauthorized("Invalid or missing User ID in token.");

        //    if (_user.CompanyId() == Guid.Empty)
        //        return Unauthorized("Invalid or missing Company ID in token.");

        //    if (!await _user.HasPermissionAsync(loggedInUserId, _options.MRFPermissions.MRFView, ct))
        //        throw new SecurityException("You do not have permission.");

        //    var result = await _service.GetApprovedMrfByCeoAsync(
        //        _user.CompanyId(),
        //        (short?)_user.BranchId(),
        //        mrfId,
        //        statusId,
        //        pageNo,
        //        pageSize,
        //        ct
        //    );

        //    return Ok(result);
        //}

        [HttpGet("approved-mrf")]
        public async Task<IActionResult> GetApprovedMrf(
     [FromQuery] int? mrfId,
     [FromQuery] int? statusId,
     [FromQuery] int pageNo = 1,
     [FromQuery] int pageSize = 10,
     CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (_user.CompanyId() == Guid.Empty)
                return Unauthorized("Invalid or missing Company ID in token.");

            // Get role from token claims
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            if (string.IsNullOrWhiteSpace(roleClaim))
                throw new SecurityException("User role not found in token.");

            PagedResult<MrfMasterDto> result;

            if (roleClaim.Equals("HR Manager", StringComparison.OrdinalIgnoreCase))
            {
                if (!await _user.HasPermissionAsync(loggedInUserId, _options.MRFPermissions.MRFViewHR, ct))
                    throw new SecurityException("You do not have permission.");

                result = await _service.GetAllMrfsWithHrvpAndCeoStatusAsync(
                    _user.CompanyId(),
                    (short?)_user.BranchId(),
                    mrfId,
                    statusId,
                    pageNo,
                    pageSize,
                    ct);
            }
            else if (roleClaim.Equals("CEO", StringComparison.OrdinalIgnoreCase))
            {
                if (!await _user.HasPermissionAsync(loggedInUserId, _options.MRFPermissions.MRFView, ct))
                    throw new SecurityException("You do not have permission.");

                result = await _service.GetApprovedMrfByCeoAsync(
                    _user.CompanyId(),
                    (short?)_user.BranchId(),
                    mrfId,
                    statusId,
                    pageNo,
                    pageSize,
                    ct);
            }
            else
            {
                throw new SecurityException("Access denied: Only HR Manager or CEO can view this data.");
            }

            if (result.Items == null || !result.Items.Any())
                return NotFound("No MRFs found.");

            return Ok(result);
        }


    }
}
