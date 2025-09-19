using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/membership")]
    [ApiController]
    public class MembershipController : ControllerBase
    {
        private readonly IMembershipService _membershipService;
        private readonly CurrentUserAccessor _user;

        public MembershipController(IMembershipService membershipService, CurrentUserAccessor user)
        {
            _membershipService = membershipService;
            _user = user;
        }
        /// <summary>
        /// Gets a list of memberships with optional filters (membershipId, isActive).
        /// </summary>

        [HttpGet("get-all-memberships")]
        public async Task<IActionResult> GetMembershipList(CancellationToken ct, int? membershipId = null, bool? isActive = null)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (membershipId.HasValue && membershipId <= 0)
                return BadRequest("membershipId must be greater than zero.");

            var result = await _membershipService.GetMembershipListAsync(userId, membershipId, isActive, ct);
            return Ok(result);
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
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                var result = await _membershipService.CreateMembershipAsync(dto, userId, ct);
                return result ? Ok("Membership created successfully.") : StatusCode(500, "Membership creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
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
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                return BadRequest("EditedBy is required.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                var result = await _membershipService.UpdateMembershipAsync(dto, userId, ct);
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
                return BadRequest("Invalid membershipId .");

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
    }
}
