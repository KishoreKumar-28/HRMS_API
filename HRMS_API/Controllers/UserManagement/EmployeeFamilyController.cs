using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing employee family records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Route("api/employee-family")]
    [ApiController]
    public class EmployeeFamilyController : ControllerBase
    {
        private readonly IEmployeeFamilyService _employeeFamilyService;
        private readonly CurrentUserAccessor _user;
        /// <summary>
        /// Initializes a new instance of the EmployeeFamilyController.
        /// </summary>
        /// <param name="employeeFamilyService">Service for employee family operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public EmployeeFamilyController(IEmployeeFamilyService employeeFamilyService, CurrentUserAccessor user)
        {
            _employeeFamilyService = employeeFamilyService;
            _user = user;
        }
        /// <summary>
        /// Gets a paged list of employee family records with optional filters (userId, isActive).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter. Must be greater than zero if provided.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <returns>
        /// 200 OK with paged employee family list, 400 BadRequest if parameters are invalid, 401 Unauthorized if user is invalid.
        /// </returns>
        [HttpGet("get-gll-employee-families")]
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
        /// <summary>
        /// Creates a new employee family record for the current user.
        /// </summary>
        /// <param name="dto">Employee family transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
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
        /// <summary>
        /// Updates an existing employee family record for the current user.
        /// </summary>
        /// <param name="dto">Employee family update transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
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
        /// <summary>
        /// Deletes (soft delete) an employee family record by ID.
        /// </summary>
        /// <param name="id">ID of the employee family record to delete. Must be greater than zero.</param>
        /// <param name="deletedBy">ID of the user performing the deletion. Must be greater than zero.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if id or deletedBy is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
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
