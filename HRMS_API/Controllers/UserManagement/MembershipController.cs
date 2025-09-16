using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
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

        [HttpGet("GetAllMemberships")]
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
