using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Authorize]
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProfileCompletion([FromQuery] int userId, CancellationToken ct)
        {
            if (userId <= 0)
                return BadRequest("Invalid userId.");

            var percentage = await _service.GetProfileCompletionDetailsAsync(userId, ct);
            return Ok(new { UserId = userId, ProfileCompletion = percentage });
        }



    }
}
