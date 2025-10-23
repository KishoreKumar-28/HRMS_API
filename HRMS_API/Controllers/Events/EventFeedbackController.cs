using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendGrid.Helpers.Errors.Model;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.Events
{
    /// <summary>
    /// Controller for managing event feedback.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class EventFeedbackController : ControllerBase
    {
        private readonly IFeedbackService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="EventFeedbackController"/> class.
        /// </summary>
        /// <param name="service">The service to handle feedback operations.</param>
        /// <param name="user">Accessor for the current user information.</param>
        public EventFeedbackController(IFeedbackService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Adds feedback for an event.
        /// </summary>
        /// <param name="dto">The feedback data transfer object.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
        /// <exception cref="ArgumentException">Thrown if the feedback data is invalid.</exception>
        [HttpPost("add")]
        public async Task<IActionResult> AddFeedback([FromBody] FeedbackDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                AppLogger.Warn($"[Controller] AddFeedback failed: dto was null. User={_user.UserIdInt()}");
                return BadRequest("Invalid feedback data");
            }

            var userId = _user.UserIdInt();
            var id = await _service.CreateFeedback(dto, userId, cancellationToken);

            AppLogger.Info($"[Controller] Feedback {id} added for Event={dto.EventId} by User={userId}");

            return StatusCode(StatusCodes.Status201Created, new { FeedbackId = id, Message = "Feedback added successfully" });
        }

        /// <summary>
        /// Updates an existing feedback entry.
        /// </summary>
        /// <param name="feedbackId">The ID of the feedback to update.</param>
        /// <param name="dto">The updated feedback data transfer object.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the update operation.</returns>
        /// <exception cref="ArgumentException">Thrown if the feedback data is invalid.</exception>
        [HttpPut("{feedbackId}")]
        public async Task<IActionResult> UpdateFeedback(int feedbackId, [FromBody] FeedbackDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                AppLogger.Warn($"[Controller] UpdateFeedback failed: dto was null. FeedbackId={feedbackId}, User={_user.UserIdInt()}");
                return BadRequest("Invalid feedback data");
            }

            var userId = _user.UserIdInt();
            await _service.UpdateFeedback(feedbackId, dto, userId, cancellationToken);

            AppLogger.Info($"[Controller] Feedback {feedbackId} updated by User={userId}");

            return Ok(new { Message = "Feedback updated successfully" });
        }

        /// <summary>
        /// Deletes an existing feedback entry.
        /// </summary>
        /// <param name="feedbackId">The ID of the feedback to delete.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the delete operation.</returns>
        [HttpDelete("{feedbackId}")]
        public async Task<IActionResult> DeleteFeedback(int feedbackId, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            await _service.DeleteFeedback(feedbackId, userId, cancellationToken);

            AppLogger.Info($"[Controller] Feedback {feedbackId} deleted by User={userId}");

            return Ok(new { Message = "Feedback deleted successfully" });
        }

        /// <summary>
        /// Retrieves feedback for a specific feedback ID.
        /// </summary>
        /// <param name="feedbackId">The ID of the feedback to retrieve.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> containing the feedback details.</returns>
        /// <exception cref="NotFoundException">Thrown if the feedback with the specified ID is not found.</exception>
        [HttpGet("{feedbackId}")]
        public async Task<IActionResult> GetFeedbackById(int feedbackId, CancellationToken cancellationToken = default)
        {
            var feedback = await _service.GetFeedbackById(feedbackId, cancellationToken);

            if (feedback == null)
            {
                AppLogger.Warn($"[Controller] Feedback {feedbackId} not found");
                return NotFound("Feedback not found");
            }

            AppLogger.Info($"[Controller] Feedback {feedbackId} retrieved successfully");
            return Ok(feedback);
        }

        /// <summary>
        /// Retrieves feedback for a specific event.
        /// </summary>
        /// <param name="eventId">The ID of the event for which to retrieve feedback.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of feedbacks for the event.</returns>
        [HttpGet("event/{eventId}")]
        public async Task<IActionResult> GetFeedbacksByEvent(int eventId, CancellationToken cancellationToken = default)
        {
            var feedbacks = await _service.GetFeedbacksByEvent(eventId, cancellationToken);

            AppLogger.Info($"[Controller] Retrieved {feedbacks.Count()} feedback(s) for Event={eventId}");

            return Ok(feedbacks);
        }

        /// <summary>
        /// Retrieves feedback provided by a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user for whom to retrieve feedback.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of feedbacks by the user.</returns>
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetFeedbacksByUser(int userId, CancellationToken cancellationToken = default)
        {
            var feedbacks = await _service.GetFeedbacksByUser(userId, cancellationToken);

            AppLogger.Info($"[Controller] Retrieved {feedbacks.Count()} feedback(s) by User={userId}");

            return Ok(feedbacks);
        }
    }
}
