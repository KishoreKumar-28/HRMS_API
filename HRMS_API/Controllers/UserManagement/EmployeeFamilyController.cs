using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeFamilyController : ControllerBase
    {
        private readonly IEmployeeFamilyService _employeeFamilyService;
        private readonly CurrentUserAccessor _user;

        public EmployeeFamilyController(IEmployeeFamilyService employeeFamilyService, CurrentUserAccessor user)
        {
            _employeeFamilyService = employeeFamilyService;
            _user = user;
        }

        [HttpGet("GetAllEmployeeFamilies")]
        public async Task<IActionResult> GetEmployeeFamilyList(
      CancellationToken ct,
      int? employeeFamilyId = null,   // new param
      int? userId = null,
      bool? isActive = null,
      string? searchText = null,      // new param
      int pageNo = 1,
      int pageSize = 10)
        {
            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");

            if (pageNo <= 0)
                return BadRequest("pageNo must be greater than zero.");

            if (pageSize <= 0)
                return BadRequest("pageSize must be greater than zero.");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            PagedResult<EmployeeFamilyDto> result;

            // If basic user, only show their own created records
            if (_user.Roles.Contains("Basic User"))
            {
                result = await _employeeFamilyService.GetEmployeeFamiliesAsync(
                    loggedInUserId,
                    loggedInUserId,
                    employeeFamilyId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    ct);
            }
            else
            {
                result = await _employeeFamilyService.GetEmployeeFamiliesAsync(
                    loggedInUserId,
                    userId,
                    employeeFamilyId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    ct);
            }

            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateEmployeeFamilyAsync([FromBody] EmployeeFamilyInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _employeeFamilyService.CreateEmployeeFamilyAsync(dto, userIdFromToken, ct);
                return result ? Ok("Employee family record created successfully.") : StatusCode(500, "Creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateEmployeeFamilyAsync([FromBody] EmployeeFamilyUpdateDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _employeeFamilyService.UpdateEmployeeFamilyAsync(dto, userIdFromToken, ct);
                return result ? Ok("Employee family record updated successfully.") : StatusCode(500, "Update failed.");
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
        public async Task<IActionResult> DeleteEmployeeFamily(int id, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0 || deletedBy <= 0)
                return BadRequest("Invalid id or deletedBy.");

            try
            {
                var result = await _employeeFamilyService.DeleteEmployeeFamilyAsync(id, deletedBy, reason, ct);
                return result ? Ok("Employee family record deleted successfully.") : StatusCode(500, "Delete failed.");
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
