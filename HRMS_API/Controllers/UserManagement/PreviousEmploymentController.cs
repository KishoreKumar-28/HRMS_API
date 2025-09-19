using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreviousEmploymentController : ControllerBase
    {
        private readonly IPreviousEmploymentService _previousEmploymentService;
        private readonly CurrentUserAccessor _user;

        public PreviousEmploymentController(IPreviousEmploymentService previousEmploymentService, CurrentUserAccessor user)
        {
            _previousEmploymentService = previousEmploymentService;
            _user = user;
        }


        [HttpGet("GetAllPreviousEmployments")]
        public async Task<IActionResult> GetPreviousEmploymentList(
      CancellationToken ct,
      int? userId = null,
      int? previousEmploymentId = null,
      int? roleId = null,
      int? designationId = null,
      bool? isActive = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10)
        {
            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");
            if (roleId.HasValue && roleId <= 0)
                return BadRequest("roleId must be greater than zero.");
            if (designationId.HasValue && designationId <= 0)
                return BadRequest("designationId must be greater than zero.");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            PagedResult<PreviousEmploymentDto> result;

            if (_user.Roles.Contains("Basic User"))
            {
                result = await _previousEmploymentService.GetPreviousEmploymentsAsync(
                    loggedInUserId, loggedInUserId, previousEmploymentId, roleId, designationId, isActive, searchText, pageNo, pageSize, ct);
            }
            else
            {
                result = await _previousEmploymentService.GetPreviousEmploymentsAsync(
                    loggedInUserId, userId, previousEmploymentId, roleId, designationId, isActive, searchText, pageNo, pageSize, ct);
            }

            return Ok(result);
        }



        [HttpPost("create")]
        public async Task<IActionResult> CreatePreviousEmploymentAsync([FromBody] PreviousEmploymentInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _previousEmploymentService.CreatePreviousEmploymentAsync(dto, userIdFromToken, ct);
                return result ? Ok("Previous employment created successfully.") : StatusCode(500, "Creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePreviousEmploymentAsync([FromBody] PreviousEmploymentUpdateDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _previousEmploymentService.UpdatePreviousEmploymentAsync(dto, userIdFromToken, ct);
                return result ? Ok("Previous employment updated successfully.") : StatusCode(500, "Update failed.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeletePreviousEmployment(int id, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0 || deletedBy <= 0)
                return BadRequest("Invalid id or deletedBy.");

            try
            {
                var result = await _previousEmploymentService.DeletePreviousEmploymentAsync(id, deletedBy, reason, ct);
                return result ? Ok("Previous employment deleted successfully.") : StatusCode(500, "Delete failed.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
