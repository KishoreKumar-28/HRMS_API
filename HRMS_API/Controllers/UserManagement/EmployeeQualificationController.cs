using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing employee qualification records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Route("api/employee-qualification")]
    [ApiController]
    public class EmployeeQualificationController : ControllerBase
    {
        private readonly IEmployeeQualificationService _employeeQualificationService;
        private readonly CurrentUserAccessor _user;

        public EmployeeQualificationController(IEmployeeQualificationService employeeQualificationService, CurrentUserAccessor user)
        {
            _employeeQualificationService = employeeQualificationService;
            _user = user;
        }

        [HttpGet("get-all-employee-qualifications")]
        public async Task<IActionResult> GetEmployeeQualificationList(
    CancellationToken ct,
    int? qualificationId = null,  // new param
    int? userId = null,
    bool? isActive = null,
    string? searchText = null,    // new param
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

            PagedResult<EmployeeQualificationDto> result;

            if (_user.Roles.Contains("Basic User"))
            {
                // Basic user → only their own records
                result = await _employeeQualificationService.GetEmployeeQualificationsAsync(
                    loggedInUserId,
                    loggedInUserId,
                    qualificationId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    ct);
            }
            else
            {
                // Admin/HR/Manager → full access
                result = await _employeeQualificationService.GetEmployeeQualificationsAsync(
                    loggedInUserId,
                    userId,
                    qualificationId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    ct);
            }

            AppLogger.Info($"[Controller] UserId={loggedInUserId} fetched employee qualifications. Count={result.Items.Count()}");

            return Ok(result);
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateEmployeeQualificationAsync([FromBody] EmployeeQualificationInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _employeeQualificationService.CreateEmployeeQualificationAsync(dto, userIdFromToken, ct);
                return result ? Ok("Employee qualification created successfully.") : StatusCode(500, "Creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateEmployeeQualificationAsync([FromBody] EmployeeQualificationUpdateDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _employeeQualificationService.UpdateEmployeeQualificationAsync(dto, userIdFromToken, ct);
                return result ? Ok("Employee qualification updated successfully.") : StatusCode(500, "Update failed.");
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
        public async Task<IActionResult> DeleteEmployeeQualification(int id, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0 || deletedBy <= 0)
                return BadRequest("Invalid id or deletedBy.");

            try
            {
                var result = await _employeeQualificationService.DeleteEmployeeQualificationAsync(id, deletedBy, reason, ct);
                return result ? Ok("Employee qualification deleted successfully.") : StatusCode(500, "Delete failed.");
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
