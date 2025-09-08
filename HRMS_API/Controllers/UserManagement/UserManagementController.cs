using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HRMS_API.Controllers.UserManagement
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserManagementController : ControllerBase
    {
        private readonly IUserManagementService _userManagementService;
        private readonly CurrentUserAccessor _user;
        public UserManagementController(IUserManagementService userManagementService, CurrentUserAccessor user)
        {
            _userManagementService = userManagementService;
            _user= user;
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
            if (_user.User == null || string.IsNullOrEmpty(_user.UserId))
            {
                return Unauthorized("Invalid or expired user token.");
            }

            //var userRoles = _user.User.FindAll("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
            //                .Select(r => r.Value)
            //                .ToList();
            //if (!userRoles.Any(r => UserManagementRoleConstants.UserCreateAllowedRoles.Contains(r)))
            //{
            //    return Forbid("Only \"HR\", \"VP HR\", \"HR Manager\", \"Super Admin\"  roles can create the user.");
            //}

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
