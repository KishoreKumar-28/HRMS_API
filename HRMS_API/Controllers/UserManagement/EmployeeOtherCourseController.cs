using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeOtherCourseController : ControllerBase
    {
        private readonly IEmployeeOtherCourseService _employeeOtherCourseService;
        private readonly CurrentUserAccessor _user;

        public EmployeeOtherCourseController(IEmployeeOtherCourseService employeeOtherCourseService, CurrentUserAccessor user)
        {
            _employeeOtherCourseService = employeeOtherCourseService;
            _user = user;
        }
        [HttpGet("GetAllEmployeeOtherCourses")]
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
