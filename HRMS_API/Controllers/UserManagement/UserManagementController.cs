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
       

        public UserManagementController(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
          
        }

        [HttpGet]
        public async Task<IActionResult> GetUserListAsync(CancellationToken ct,Guid? companyId=null, int? branchId = null, int? userId = null, string? userName = null, int? departmentId = null, int? teamId = null, int? reportingToId = null, bool? IsActive = null)
        {
            var result = await _userManagementService.GetUserListAsync(companyId,branchId, userId, userName, departmentId, teamId, reportingToId, IsActive, ct);
            if (result == null || !result.Any())
                return NotFound("No users found matching criteria.");
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] UserInDto dto, CancellationToken ct)
        {
            var result = await _userManagementService.CreateUserAsync(dto, ct);
            return result
             ? StatusCode(StatusCodes.Status201Created, "User created successfully.")
             : StatusCode(StatusCodes.Status500InternalServerError, "User creation failed.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UserInDto dto, CancellationToken ct)
        {
            var result = await _userManagementService.UpdateUserAsync(dto, ct);
            return result
            ? Ok("User updated successfully.")
            : StatusCode(StatusCodes.Status500InternalServerError, "User update failed.");

        }

        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> DeleteUser(int userId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            var result = await _userManagementService.DeleteUserAsync(userId, deletedBy, reason, ct);
            return result
            ? Ok("User deleted successfully.")
            : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete user.");

        }
        [HttpGet("paged")]
        public async Task<IActionResult> GetUserListPaged(
    CancellationToken ct,
    string? searchText = null,
    int pageNo = 1,
    int pageSize = 10)
        {
            var result = await _userManagementService.GetUserListPagedAsync(searchText, pageNo, pageSize, ct);

            if (result.Items == null || !result.Items.Any())
                return NotFound("No users found matching criteria.");

            return Ok(result);
        }
        [HttpGet("reportingto")]
        public async Task<IActionResult> GetReportListAsync(
    [FromQuery] Guid companyId,
    [FromQuery] int? branchId,
    [FromQuery] int? departmentId,
    CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                return BadRequest("CompanyId is required.");

            var result = await _userManagementService.GetReportListAsync(companyId, branchId, departmentId, ct);

            if (result == null || !result.Any())
                return NotFound("No users found matching criteria.");

            return Ok(result);
        }
    }

}

