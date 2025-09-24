using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing user medical data.
    /// </summary>
    /// <remarks>
    /// Each endpoint uses CurrentUserAccessor to resolve the calling user from the request token.
    /// Endpoints return standard HTTP status codes: 200 for success, 400 for bad requests, 401 for invalid token,
    /// 404 when a resource is not found, and 500 for internal errors.
    /// </remarks>
    [Route("api/medical-data")]
    [ApiController]
    public class MedicalDataController : ControllerBase
    {
        private readonly IMedicalDataService _medicalDataService;
        private readonly CurrentUserAccessor _user;
        /// <summary>
        /// Creates a new instance of MedicalDataController.
        /// </summary>
        /// <param name="medicalDataService">Service that contains business logic for medical data operations.</param>
        /// <param name="user">Accessor to retrieve information about the current authenticated user.</param>
        public MedicalDataController(IMedicalDataService medicalDataService, CurrentUserAccessor user)
        {
            _medicalDataService = medicalDataService;
            _user = user;
        }
        /// <summary>
        /// Retrieves medical data records.
        /// </summary>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <param name="medicalId">Optional medical record id to filter the results. Must be greater than zero if provided.</param>
        /// <param name="isActive">Optional filter to return only active/inactive records.</param>
        /// <returns>
        /// 200 OK with a collection of MedicalDataDto on success.
        /// 400 BadRequest if medicalId is invalid.
        /// 401 Unauthorized if user information in token is invalid.
        /// </returns>
        [HttpGet("get-all-medical-data")]
        public async Task<IActionResult> GetMedicalDataList(CancellationToken ct, int? medicalId = null, bool? isActive = null)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (medicalId.HasValue && medicalId <= 0)
                return BadRequest("medicalId must be greater than zero.");

            var result = await _medicalDataService.GetMedicalDataListAsync(userId, medicalId, isActive, ct);
            return Ok(result);
        }
        /// <summary>
        /// Creates a new medical data record for the current user.
        /// </summary>
        /// <param name="dto">Medical data payload to create. Must not be null.</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>
        /// 200 OK when creation succeeds.
        /// 400 BadRequest when the input dto is null.
        /// 401 Unauthorized when user information in token is invalid.
        /// 500 InternalServerError when creation fails or an exception occurs.
        [HttpPost("create")]
        public async Task<IActionResult> CreateMedicalDataAsync([FromBody] MedicalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid medical data input.");
           
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                var result = await _medicalDataService.CreateMedicalDataAsync(dto, userId, ct);
                return result ? Ok("Medical data created successfully.") : StatusCode(500, "Medical data creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Updates an existing medical data record for the current user.
        /// </summary>
        /// <param name="dto">Medical data payload containing updates. Must not be null and should include MedicalId for the record to update.</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>
        /// 200 OK when update succeeds.
        /// 400 BadRequest when the input dto is null.
        /// 401 Unauthorized when user information in token is invalid.
        /// 500 InternalServerError when update fails or an exception occurs.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateMedicalDataAsync([FromBody] MedicalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid medical data input.");            

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                var result = await _medicalDataService.UpdateMedicalDataAsync(dto, userId, ct);
                return result ? Ok("Medical data updated successfully.") : StatusCode(500, "Medical data update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Deletes a medical data record by id for the current user.
        /// </summary>
        /// <param name="medicalId">Id of the medical record to delete. Must be greater than zero.</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>
        /// 200 OK when deletion succeeds.
        /// 400 BadRequest when medicalId is invalid.
        /// 401 Unauthorized when user information in token is invalid.
        /// 404 NotFound when the record to delete does not exist.
        /// 500 InternalServerError for other failures.
        /// </returns>
        [HttpDelete("delete/{medicalId}")]
        public async Task<IActionResult> DeleteMedicalData(int medicalId, CancellationToken ct)
        {
            if (medicalId <= 0)
                return BadRequest("Invalid medicalId or deletedBy.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                var result = await _medicalDataService.DeleteMedicalDataAsync(medicalId, userId, ct);
                return result ? Ok("Medical data deleted successfully.") : StatusCode(500, "Failed to delete medical data.");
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
        /// Gets a paged list of medical data with optional filters (userId, medicalId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="medicalId">Optional medical ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (matches user name, emp code, or email).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of medical data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-medical-data-list-paged")]
        public async Task<IActionResult> GetMedicalDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? medicalId = null,
            bool? isActive = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null)
        {
            var result = await _medicalDataService.GetMedicalDataListPagedAsync(
                searchText,
                userId,
                medicalId,
                isActive,
                pageNo,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
                return NotFound("No medical data found matching criteria.");

            return Ok(result);
        }
    }
}
