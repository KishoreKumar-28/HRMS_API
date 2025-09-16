using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class EventPostsController : ControllerBase
    {
        private readonly IEventPostService _service;
        private readonly CurrentUserAccessor _user;

        public EventPostsController(IEventPostService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] EventPostDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            var id = await _service.CreatePost(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, new { PostId = id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(int id, [FromBody] EventPostDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            await _service.UpdatePost(id, dto, userId, cancellationToken);
            return Ok("Post updated successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPostById(int id, CancellationToken cancellationToken = default)
        {
            var post = await _service.GetPostById(id, cancellationToken);
            return post == null ? NotFound() : Ok(post);
        }

        [HttpGet("event/{eventId}")]
        public async Task<IActionResult> GetAllPosts(int eventId, CancellationToken cancellationToken = default)
        {
            var posts = await _service.GetAllPosts(eventId, cancellationToken);
            return Ok(posts);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            await _service.DeletePost(id, userId, cancellationToken);
            return Ok("Post deleted successfully");
        }
    }
}
