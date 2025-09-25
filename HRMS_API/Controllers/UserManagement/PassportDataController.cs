using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing passport data records.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 400 for bad requests, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/passport-data")]
    [ApiController]
    public class PassportDataController : ControllerBase
    {
        private readonly IPassportDataService _passportDataService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        /// <summary>
        /// Initializes a new instance of the PassportDataController.
        /// </summary>
        /// <param name="passportDataService">Service for passport data operations.</param>
        public PassportDataController(IPassportDataService passportDataService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _passportDataService = passportDataService;
            _user = user;
            _options = options.Value;
        }
        
        /// <summary>
        /// Creates a new passport data record.
        /// </summary>
        /// <param name="dto">Passport data transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 201 Created on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreatePassportData([FromBody] PassportDatumInDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewUsers))
            {
                if (dto.UserId != userId)
                {
                    throw new ForbiddenException("You are only allowed to create passport data for your own account.");
                }
            }
            else if (!await _user.HasPermissionAsync(userId, _options.UserManagement.ManageUsers))
            {
                throw new ForbiddenException("You do not have permission to create passport data.");
            }
            var result = await _passportDataService.CreatePassportDataAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "Passport data created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Passport data creation failed.");
        }
        /// <summary>
        /// Updates an existing passport data record.
        /// </summary>
        /// <param name="dto">Passport data transfer object with updated information.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdatePassportData([FromBody] PassportDatumInDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewUsers))
            {
                if (dto.UserId != userId)
                {
                    throw new ForbiddenException("You are only allowed to update passport data for your own account.");
                }
            }
            else if (!await _user.HasPermissionAsync(userId, _options.UserManagement.ManageUsers))
            {
                throw new ForbiddenException("You do not have permission to update passport data.");
            }
            var result = await _passportDataService.UpdatePassportDataAsync(dto, ct);
            return result
                ? Ok("Passport data updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Passport data update failed.");
        }
        /// <summary>
        /// Deletes (soft delete) a passport data record by ID.
        /// </summary>
        /// <param name="passportId">ID of the passport data record to delete.</param>
        /// <param name="deletedBy">ID of the user performing the deletion.</param>
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{passportId}")]
        public async Task<IActionResult> DeletePassportData(int passportId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }


            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewUsers))
            {
                if (deletedBy != userId)
                {
                    throw new ForbiddenException("You are only allowed to delete your own passport data.");
                }
            }
            else if (!await _user.HasPermissionAsync(userId, _options.UserManagement.ManageUsers))
            {
                throw new ForbiddenException("You do not have permission to delete passport data.");
            }

            var result = await _passportDataService.DeletePassportDataAsync(passportId, deletedBy, reason, ct);
            return result
                ? Ok("Passport data deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete passport data.");
        }
        /// <summary>
        /// Gets a paged list of passport data with optional filters (userId, passportId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="passportId">Optional passport ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">Optional search text filter (matches number, name, place of issue).</param>
        /// <param name="pageNo">Optional Page number</param>
        /// <param name="pageSize">Optional Page size </param>
        /// <returns>
        /// 200 OK with a paged result of passport data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-passport-data-list")]
        public async Task<IActionResult> GetPassportDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? passportId = null,
            bool? isActive = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null)
        {
            var loguserId = _user.UserIdInt();
            if (loguserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(loguserId, _options.UserManagement.ViewUsers))
            {
                if (userId != loguserId)
                {
                    throw new ForbiddenException("You are only allowed to view passport data for your own account.");
                }
            }
            else if (!await _user.HasPermissionAsync(loguserId, _options.UserManagement.ManageUsers))
            {
                throw new ForbiddenException("You do not have permission to view passport data.");
            }

            var result = await _passportDataService.GetPassportDataListPagedAsync(
                searchText,
                userId,
                passportId,
                isActive,
                pageNo,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
                return NotFound("No passport data found matching criteria.");

            return Ok(result);
        }

    }
}
