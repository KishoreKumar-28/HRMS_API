

using HRMS_Application.Interfaces.StatusService;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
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
        public readonly IStatusService _statusService;

        public MrfMasterController(IMRFService service, CurrentUserAccessor user,IOptions<PermissionSettings> options,IStatusService statusService)
        {
            _service = service;
            _user = user;
            _options = options.Value;
            _statusService = statusService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetMrfStatusSummary(
         CancellationToken ct,
         int? mrfId = null,
         bool? isActive = null,
         int pageNo = 1,
         int pageSize = 10,
         string? searchText = null) 
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFViewSelf, ct))
                throw new SecurityException("You do not have permission to create MRF.");
            var result = await _service.GetMrfStatusSummaryAsync(
                mrfId, isActive, pageNo, pageSize, loggedInUserId, searchText, ct);

            return Ok(result);
        }



        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] MrfMasterInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFCreate, ct))
                throw new SecurityException("You do not have permission to create MRF.");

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
            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFDelete, ct))
                throw new SecurityException("You do not have permission to create MRF.");
            var result = await _service.DeleteMrfMasterAsync(mrfId, loggedInUserId, ct);
            return result ? Ok("MRF deleted successfully.") : StatusCode(500, "Failed to delete MRF.");
        }
        [HttpPost("status/update")]
        public async Task<IActionResult> UpdateMrfStatus([FromBody] UpdateMrfStatusDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");
            if (dto == null)
                return BadRequest("Invalid MRF Status data input.");
            var dtoStaus = await _statusService.GetStatusById(dto.StatusId, ct);
            if (dtoStaus == null)
                throw new InvalidOperationException("status not found in the system.");
            if(await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFApprove, ct) && StatusConstants.Approved == dtoStaus.StatusAction)
            {
                await _service.UpdateMrfStatusAsync(dto, loggedInUserId, ct);
                return Ok(new { Message = $"MRF {dto.MrfId} updated with status {dto.StatusId} successfully." });
            }
            else if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFReject, ct) && StatusConstants.Rejected == dtoStaus.StatusAction)
            {
                await _service.UpdateMrfStatusAsync(dto, loggedInUserId, ct);
                return Ok(new { Message = $"MRF {dto.MrfId} updated with status {dto.StatusId} successfully." });
            }
            else if(await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFHold, ct) && StatusConstants.OnHold == dtoStaus.StatusAction)
            {
                await _service.UpdateMrfStatusAsync(dto, loggedInUserId, ct);
                return Ok(new { Message = $"MRF {dto.MrfId} updated with status {dto.StatusId} successfully." });
            }
            throw new SecurityException("You do not have permission to update MRF Status.");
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
      [FromQuery] string? searchText = null,
      CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (_user.CompanyId() == Guid.Empty)
                return Unauthorized("Invalid or missing Company ID in token.");

            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            if (string.IsNullOrWhiteSpace(roleClaim))
                throw new SecurityException("User role not found in token.");

            PagedResult<MrfMasterDto> result;

            if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFViewApproved, ct))
            {
                //if (!await _user.HasPermissionAsync(loggedInUserId, _options.MRFPermissions.MRFViewHR, ct))
                //    throw new SecurityException("You do not have permission.");

                result = await _service.GetAllMrfsWithHrvpAndCeoStatusAsync(
                    _user.CompanyId(),
                    (short?)_user.BranchId(),
                    mrfId,
                    statusId,
                    searchText, // <-- pass searchText
                    pageNo,
                    pageSize,
                    ct);
            }
            else if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFView, ct))
            {
                //if (!await _user.HasPermissionAsync(loggedInUserId, _options.MRFPermissions.MRFView, ct))
                //    throw new SecurityException("You do not have permission.");

                result = await _service.GetApprovedMrfByCeoAsync(
                    _user.CompanyId(),
                    (short?)_user.BranchId(),
                    mrfId,
                    statusId,
                    searchText, // <-- pass searchText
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
        
        
        [HttpGet("hr-users")]  
        public async Task<IActionResult> GetHRUsersAsync(CancellationToken ct = default)
        {
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();
            if (companyId == Guid.Empty)
                return BadRequest("CompanyId is required.");
            var hrUsers = await _service.GetHRUsersAsync(companyId, branchId, ct);
                return Ok(hrUsers);
           
        }


    }
}
