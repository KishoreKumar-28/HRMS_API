using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserManagementController : ControllerBase
    {
        private readonly IUserManagementService _userManagementService;
        public UserManagementController(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserListAsync(int? branchId = null, int? userId = null, string? userName = null, int? departmentId = null, int? teamId = null, int? reportingToId = null)
        {
            if (branchId <= 0)
            {
                return BadRequest("branchId must be greater than zero.");
            }

            if (userId <= 0)
            {
                return BadRequest("userId must be greater than zero.");
            }

            if (departmentId <= 0)
            {
                return BadRequest("departmentId must be greater than zero.");
            }

            if (teamId <= 0)
            {
                return BadRequest("teamId must be greater than zero.");
            }

            if (reportingToId <= 0)
            {
                return BadRequest("reportingToId must be greater than zero.");
            }
            var result = await _userManagementService.GetUserListAsync(branchId, userId, userName);

            return Ok(result);
        }

        [HttpPost("create-or-update")]
        public async Task<IActionResult> CreateOrUpdateUser([FromBody] UserInDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request. No data received.");

            if (dto.BranchId <= 0 || dto.DepartmentId <= 0 || dto.TeamId <= 0 ||
        dto.WeekScheduleId <= 0 || dto.ShiftId <= 0 || dto.DesignationId <= 0)
            {
                return BadRequest("Invalid organizational details. Please check branch, department, team, etc.");
            }

            var isUpdate = dto.UserId > 0;

            if (isUpdate && (!dto.EditedBy.HasValue || dto.EditedBy <= 0))
                return BadRequest("EditedBy is required for updating a user.");

            if (!isUpdate && (!dto.AddedBy.HasValue || dto.AddedBy <= 0))
                return BadRequest("AddedBy is required for creating a new user.");

            try
            {
                var success = await _userManagementService.CreateOrUpdateUserAsync(dto);
                return success ? Ok("User saved successfully.") : StatusCode(500, "Failed to save user.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                // Log error here
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
