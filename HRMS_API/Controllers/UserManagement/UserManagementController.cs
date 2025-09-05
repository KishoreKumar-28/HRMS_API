using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HRMS_API.Controllers.UserManagement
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
        public async Task<IActionResult> GetUserListAsync(CancellationToken ct,int? branchId = null, int? userId = null, string? userName = null, int? departmentId = null, int? teamId = null, int? reportingToId = null, bool? IsActive = null)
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
            var result = await _userManagementService.GetUserListAsync(branchId, userId, userName,departmentId,teamId,reportingToId,IsActive, ct);

            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] UserInDto dto,CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid user data.");
            if (dto.BranchId <= 0 || dto.DepartmentId <= 0 || dto.TeamId <= 0 ||
       dto.WeekScheduleId <= 0 || dto.ShiftId <= 0 || dto.DesignationId <= 0)
            {
                return BadRequest("Invalid organizational details. Please check branch, department, team, etc.");
            }
           
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required for creating a new user.");


            try
            {
                var result = await _userManagementService.CreateUserAsync(dto,ct);
                return result ? Ok("User created successfully.") : StatusCode(500, "User creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UserInDto dto, CancellationToken ct)
        {
            if (dto == null || dto.UserId <= 0) return BadRequest("Invalid user data.");
            if (dto.BranchId <= 0 || dto.DepartmentId <= 0 || dto.TeamId <= 0 ||
       dto.WeekScheduleId <= 0 || dto.ShiftId <= 0 || dto.DesignationId <= 0)
            {
                return BadRequest("Invalid organizational details. Please check branch, department, team, etc.");
            }
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                return BadRequest("EditedBy is required for updating a user.");

            try
            {
                var result = await _userManagementService.UpdateUserAsync(dto,ct);
                return result ? Ok("User updated successfully.") : StatusCode(500, "User update failed.");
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

        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> SoftDeleteUser(int userId, [FromQuery] int deletedBy, [FromQuery] string reason,CancellationToken ct)
        {
            if (userId <= 0 || deletedBy <= 0) return BadRequest("Invalid user ID or deletedBy.");

            try
            {
                var result = await _userManagementService.DeleteUserAsync(userId, deletedBy, reason, ct);
                return result ? Ok("User deleted successfully.") : StatusCode(500, "Failed to delete user.");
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
