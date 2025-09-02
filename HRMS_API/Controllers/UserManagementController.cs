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
    }
}
