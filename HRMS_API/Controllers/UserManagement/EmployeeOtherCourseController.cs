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
    /// API endpoints for managing employee other course records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Route("api/employee-other-course")]
    [ApiController]
    public class EmployeeOtherCourseController : ControllerBase
    {
        private readonly IEmployeeOtherCourseService _employeeOtherCourseService;
        private readonly CurrentUserAccessor _user;
        /// <summary>
        /// Initializes a new instance of the EmployeeOtherCourseController.
        /// </summary>
        /// <param name="employeeOtherCourseService">Service for employee other course operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public EmployeeOtherCourseController(IEmployeeOtherCourseService employeeOtherCourseService, CurrentUserAccessor user)
        {
            _employeeOtherCourseService = employeeOtherCourseService;
            _user = user;
        }
        /// <summary>
        /// Gets a paged list of employee other course records with optional filters (userId, isActive).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter. Must be greater than zero if provided.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <returns>
        /// 200 OK with paged employee other course list, 400 BadRequest if parameters are invalid, 401 Unauthorized if user is invalid.
        /// </returns>

        [HttpGet("get-all-employee-other-courses")]
        public async Task<IActionResult> GetEmployeeOtherCourseList(
     CancellationToken ct,
     int? employeeOtherCourseId = null,  
     int? userId = null,
     bool? isActive = null,
     string? searchText = null,         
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

            PagedResult<EmployeeOtherCourseDto> result;

           
            if (_user.Roles.Contains("Basic User"))
            {
                result = await _employeeOtherCourseService.GetEmployeeOtherCoursesAsync(
                    loggedInUserId,
                    loggedInUserId,
                    employeeOtherCourseId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    ct);
            }
            else
            {
                result = await _employeeOtherCourseService.GetEmployeeOtherCoursesAsync(
                    loggedInUserId,
                    userId,
                    employeeOtherCourseId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    ct);
            }

            AppLogger.Info($"[Controller] UserId={loggedInUserId} fetched employee other courses. Count={result.Items.Count()}");

            return Ok(result);
        }

        /// <summary>
        /// Creates a new employee other course record for the current user.
        /// </summary>
        /// <param name="dto">Employee other course transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateEmployeeOtherCourseAsync([FromBody] EmployeeOtherCourseInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _employeeOtherCourseService.CreateEmployeeOtherCourseAsync(dto, userIdFromToken, ct);
                return result ? Ok("Employee other course created successfully.") : StatusCode(500, "Creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Updates an existing employee other course record for the current user.
        /// </summary>
        /// <param name="dto">Employee other course update transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateEmployeeOtherCourseAsync([FromBody] EmployeeOtherCourseUpdateDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _employeeOtherCourseService.UpdateEmployeeOtherCourseAsync(dto, userIdFromToken, ct);
                return result ? Ok("Employee other course updated successfully.") : StatusCode(500, "Update failed.");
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
        /// <summary>
        /// Deletes (soft delete) an employee other course record by ID.
        /// </summary>
        /// <param name="id">ID of the employee other course record to delete. Must be greater than zero.</param>
        /// <param name="deletedBy">ID of the user performing the deletion. Must be greater than zero.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if id or deletedBy is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteEmployeeOtherCourse(int id, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0 || deletedBy <= 0)
                return BadRequest("Invalid id or deletedBy.");

            try
            {
                var result = await _employeeOtherCourseService.DeleteEmployeeOtherCourseAsync(id, deletedBy, reason, ct);
                return result ? Ok("Employee other course deleted successfully.") : StatusCode(500, "Delete failed.");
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
