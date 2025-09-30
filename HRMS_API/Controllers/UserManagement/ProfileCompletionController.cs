using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileCompletionService _service;
        private readonly CurrentUserAccessor _user;

        public ProfileController(IProfileCompletionService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpGet("completion")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetProfileCompletion(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            var percentage = await _service.GetProfileCompletionPercentageAsync(userId, ct);
            return Ok(new { UserId = userId, ProfileCompletion = percentage });
        }


    }
}
