using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.UserManagement
{
    [Authorize]
    [Route("api/membership")]
    [ApiController]
    public class MembershipController : ControllerBase
    {
        private readonly IMembershipService _membershipService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        public MembershipController(IMembershipService membershipService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _membershipService = membershipService;
            _user = user;
            _options = options.Value;
        }
        
        /// <summary>
        /// Creates a new membership record for a user.
        /// </summary>
        /// <param name="dto">The membership input DTO.</param>
        /// <param name="ct">Cancellation token for request cancellation.</param>
        /// <returns>Returns the created membership details.</returns>

        [HttpPost("create")]
        public async Task<IActionResult> CreateMembershipAsync([FromBody] MembershipInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid membership input.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewUsers))
            {
                if (dto.UserId != userId)
                {
                    throw new ForbiddenException("You are only allowed to create membership data for your own account.");
                }
            }
            else if (!await _user.HasPermissionAsync(userId, _options.UserManagement.ManageUsers))
            {
                throw new ForbiddenException("You do not have permission to create membership data.");
            }

            dto.CreatedBy = _user.UserIdInt();
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required.");
            var result = await _membershipService.CreateMembershipAsync(dto, ct);
                return result ? Ok("Membership created successfully.") : StatusCode(500, "Membership creation failed.");
           
        }
        /// <summary>
        /// Updates an existing membership.
        /// </summary>
        /// <param name="dto">The membership input DTO with updated values.</param>
        /// <param name="ct">Cancellation token for request cancellation.</param>
        /// <returns>Returns 200 OK with updated membership details, or 404 if not found.</returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateMembershipAsync([FromBody] MembershipInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid membership input.");
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewUsers))
            {
                if (dto.UserId != userId)
                {
                    throw new ForbiddenException("You are only allowed to update membership data for your own account.");
                }
            }
            else if (!await _user.HasPermissionAsync(userId, _options.UserManagement.ManageUsers))
            {
                throw new ForbiddenException("You do not have permission to update membership data.");
            }

            dto.EditedBy = _user.UserIdInt();

            try
            {
                var result = await _membershipService.UpdateMembershipAsync(dto, ct);
                return result ? Ok("Membership updated successfully.") : StatusCode(500, "Membership update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Deletes a membership by its ID.
        /// </summary>
        /// <param name="membershipId">The unique ID of the membership to delete.</param>
        /// <param name="ct">Cancellation token for request cancellation.</param>
        /// <returns>Returns 204 No Content if deleted, or 404 if not found.</returns>
        [HttpDelete("delete/{membershipId}")]
        public async Task<IActionResult> DeleteMembership(int membershipId, CancellationToken ct)
        {
            if (membershipId <= 0)
                return BadRequest("Invalid membershipId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                var result = await _membershipService.DeleteMembershipAsync(membershipId, userId, ct);
                return result ? Ok("Membership deleted successfully.") : StatusCode(500, "Failed to delete membership.");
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
        /// Gets a paged list of membership data with optional filters (userId, membershipId, isActive, searchText).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="userId">Optional user ID filter.</param>
        /// <param name="membershipId">Optional membership ID filter.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">
        /// Optional search text filter (e.g., user name, emp code, email, membership no, category).
        /// </param>
        /// <param name="pageNo">Optional page number.</param>
        /// <param name="pageSize">Optional page size.</param>
        /// <returns>
        /// 200 OK with a paged result of membership data,
        /// 404 NotFound if no data matches the criteria.
        /// </returns>
        [HttpGet("get-membership-data-list")]
        public async Task<IActionResult> GetMembershipDataListPagedAsync(
            CancellationToken ct,
            int? userId = null,
            int? membershipId = null,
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
                    throw new ForbiddenException("You are only allowed to view membership data for your own account.");
                }
            }
            else if (!await _user.HasPermissionAsync(loguserId, _options.UserManagement.ManageUsers))
            {
                throw new ForbiddenException("You do not have permission to view membership data.");
            }

            var result = await _membershipService.GetMembershipDataListPagedAsync(
                searchText,
                userId,
                membershipId,
                isActive,
                pageNo,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
                return NotFound("No membership data found matching criteria.");

            return Ok(result);
        }
    }
}
