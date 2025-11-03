using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Events
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EventGreetingController : ControllerBase
    {
        private readonly IEventGreetingService _service;
        private readonly CurrentUserAccessor _user;

        public EventGreetingController(IEventGreetingService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Send a greeting (ex: Birthday, Anniversary) to a recipient
        /// </summary>
        [HttpPost("send")]
        public async Task<IActionResult> SendGreeting([FromBody] EventGreetingDto dto, CancellationToken ct = default)
        {
            var senderUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (senderUserId <= 0)
                return Unauthorized("Invalid token user");

            if (companyId == Guid.Empty)
                return BadRequest("CompanyId not found in token.");

            if (dto.TemplateId <= 0)
                return BadRequest("TemplateId is required.");

            if (dto.RecipientUserIds == null || !dto.RecipientUserIds.Any())
                return BadRequest("At least one RecipientUserId is required.");

            var greetingIds = await _service.SendGreetingAsync(dto, companyId, senderUserId, ct);

            AppLogger.Info($"[Controller] Greeting(s) sent by User={senderUserId} to {dto.RecipientUserIds.Count} recipient(s).");

            return StatusCode(StatusCodes.Status201Created, new
            {
                GreetingIds = greetingIds,
                Message = "Greeting(s) sent successfully"
            });
        }

        /// <summary>
        /// Get all greetings sent by the logged-in user
        /// </summary>
        [HttpGet("sent")]
        public async Task<IActionResult> GetSentGreetings(CancellationToken ct = default)
        {
            var senderUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (senderUserId <= 0)
                return Unauthorized("Invalid token user");

            var result = await _service.GetSentGreetingsAsync(senderUserId, companyId, ct);
            return Ok(result);
        }


        /// <summary>
        /// Get all greetings received by the logged-in user
        /// </summary>
        [HttpGet("received")]
        public async Task<IActionResult> GetReceivedGreetings(CancellationToken ct = default)
        {
            var recipientUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (recipientUserId <= 0)
                return Unauthorized("Invalid token user");

            var result = await _service.GetReceivedGreetingsAsync(recipientUserId, companyId, ct);
            return Ok(result);
        }
    }
}
