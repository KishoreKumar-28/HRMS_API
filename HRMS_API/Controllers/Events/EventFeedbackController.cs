using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.Events
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class EventFeedbackController : ControllerBase
    {
        private readonly IFeedbackService _service;
        private readonly CurrentUserAccessor _user;

        public EventFeedbackController(IFeedbackService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddFeedback([FromBody] FeedbackDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            var id = await _service.CreateFeedback(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { FeedbackId = id, Message = "Feedback added successfully" });
        }

        [HttpPut("{feedbackId}")]
        public async Task<IActionResult> UpdateFeedback(int feedbackId, [FromBody] FeedbackDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            await _service.UpdateFeedback(feedbackId, dto, userId, cancellationToken);
            return Ok(new { Message = "Feedback updated successfully" });
        }

        [HttpDelete("{feedbackId}")]
        public async Task<IActionResult> DeleteFeedback(int feedbackId, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            await _service.DeleteFeedback(feedbackId, userId, cancellationToken);
            return Ok(new { Message = "Feedback deleted successfully" });
        }

        [HttpGet("{feedbackId}")]
        public async Task<IActionResult> GetFeedbackById(int feedbackId, CancellationToken cancellationToken = default)
        {
            var feedback = await _service.GetFeedbackById(feedbackId, cancellationToken);
            if (feedback == null) return NotFound();
            return Ok(feedback);
        }

        [HttpGet("event/{eventId}")]
        public async Task<IActionResult> GetFeedbacksByEvent(int eventId, CancellationToken cancellationToken = default)
        {
            var feedbacks = await _service.GetFeedbacksByEvent(eventId, cancellationToken);
            return Ok(feedbacks);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetFeedbacksByUser(int userId, CancellationToken cancellationToken = default)
        {
            var feedbacks = await _service.GetFeedbacksByUser(userId, cancellationToken);
            return Ok(feedbacks);
        }
    }
}
