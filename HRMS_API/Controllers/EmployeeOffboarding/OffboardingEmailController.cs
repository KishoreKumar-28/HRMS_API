using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public sealed class OffboardingEmailController : ControllerBase
    {
        private readonly IOffboardingEmailService _emailService;
        private readonly CurrentUserAccessor _user;

        public OffboardingEmailController(IOffboardingEmailService emailService, CurrentUserAccessor user)
        {
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Sends an exit interview reminder email to the employee for the specified offboarding.
        /// </summary>
        [HttpPost("{offboardId:long}/exit-interview/reminder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SendExitInterviewReminder(long offboardId)
        {
            if (offboardId <= 0)
                return BadRequest("Invalid offboardId");

            var userId = _user.UserIdInt();

            try
            {
                var sent = await _emailService.SendExitInterviewReminderAsync(offboardId, userId);
                if (!sent)
                    return BadRequest("Failed to send exit interview reminder.");

                return Ok(new { message = "Exit interview reminder sent." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return BadRequest("An unexpected error occurred while sending the reminder.");
            }
        }
    }
}
