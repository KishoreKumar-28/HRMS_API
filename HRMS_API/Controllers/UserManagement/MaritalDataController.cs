using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing marital data records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Route("api/marital-data")]
    [ApiController]
    public class MaritalDataController : ControllerBase
    {
        private readonly IMaritalDataService _maritalDataService;
        private readonly CurrentUserAccessor _user;
        /// <summary>
        /// Initializes a new instance of the MaritalDataController.
        /// </summary>
        /// <param name="maritalDataService">Service for marital data operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public MaritalDataController(IMaritalDataService maritalDataService, CurrentUserAccessor user)
        {
            _maritalDataService = maritalDataService;
            _user = user;
        }
        /// <summary>
        /// Gets a list of marital data with optional filters (maritalInfoId, isActive).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="martialInfoId">Optional marital info ID filter. Must be greater than zero if provided.</param>
        /// <param name="IsActive">Optional active status filter.</param>
        /// <returns>
        /// 200 OK with marital data list, 400 BadRequest if maritalInfoId is invalid, 401 Unauthorized if user is invalid.
        /// </returns>
        [HttpGet("get-all-marital-data")]
        public async Task<IActionResult> GetMaritalDataList(CancellationToken ct, int? martialInfoId = null, bool? IsActive = null)
        {           
            if (martialInfoId <= 0)
            {
                return BadRequest("martialInfoId must be greater than zero.");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var result = await _maritalDataService.GetMaritalDataListAsync(userId, martialInfoId, IsActive, ct);

            return Ok(result);
        }
        /// <summary>
        /// Creates a new marital data record for the current user.
        /// </summary>
        /// <param name="dto">Marital data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid marital data input.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
          
            try
            {
                var result = await _maritalDataService.CreateMaritalDataAsync(dto, userId, ct);
                return result ? Ok("User marital data created successfully.") : StatusCode(500, "marital data creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Updates an existing marital data record for the current user.
        /// </summary>
        /// <param name="dto">Marital data transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid marital data input.");
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            try
            {
                var result = await _maritalDataService.UpdateMaritalDataAsync(dto, userId, ct);
                return result ? Ok("User marital data updated successfully.") : StatusCode(500, "marital data update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Deletes (soft delete) a marital data record by ID for the current user.
        /// </summary>
        /// <param name="maritalInfoId">ID of the marital data record to delete. Must be greater than zero.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if maritalInfoId is invalid, 401 Unauthorized if user is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{maritalInfoId}")]
        public async Task<IActionResult> DeleteMaritalData(int maritalInfoId, CancellationToken ct)
        {
            if (maritalInfoId <= 0 ) return BadRequest("Invalid marital ID.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                var result = await _maritalDataService.DeleteMaritalDataAsync(maritalInfoId, userId, ct);
                return result ? Ok("Marital data deleted successfully.") : StatusCode(500, "Failed to delete marital data.");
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
        /// Gets a paged list of marital data with optional filters (userId, maritalId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="maritalId">Optional marital ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (e.g., user name, emp code, or email).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of marital data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-marital-data-list-paged")]
        public async Task<IActionResult> GetMaritalDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? maritalId = null,
            bool? isActive = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null)
        {
            var result = await _maritalDataService.GetMaritalDataListPagedAsync(
                searchText,
                userId,
                maritalId,
                isActive,
                pageNo,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
                return NotFound("No marital data found matching criteria.");

            return Ok(result);
        }

    }
}
