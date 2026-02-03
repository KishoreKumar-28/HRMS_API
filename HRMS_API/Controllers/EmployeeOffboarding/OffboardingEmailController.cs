using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// Provides API endpoints for sending offboarding-related emails, such as exit interview reminders, to employees.
    /// </summary>
    /// <remarks>This controller requires authentication. All actions are accessible only to authorized users.
    /// Use this controller to trigger email notifications as part of the employee offboarding process.</remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public sealed class OffboardingEmailController : ControllerBase
    {
        private readonly IOffboardingEmailService _emailService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the OffboardingEmailController class with the specified email service and
        /// current user accessor.  
        /// </summary>
        /// <param name="emailService">The service used to manage offboarding email operations. Cannot be null.</param>
        /// <param name="user">An accessor that provides information about the current user. Cannot be null.</param>
        /// <exception cref="ArgumentNullException">Thrown if emailService or user is null.</exception>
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
