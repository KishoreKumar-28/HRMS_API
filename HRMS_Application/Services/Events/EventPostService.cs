using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Event;

namespace HRMS_Application.Services.Event
{
    public class EventPostService : IEventPostService
    {
        private readonly IEventPostRepo _repository;

        public EventPostService(IEventPostRepo repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<int> CreatePost(EventPostDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var post = new EventPost
            {
                CompanyId = dto.CompanyId,
                BranchId = (short)dto.BranchId,
                EventId = dto.EventId,
                UserId = dto.UserId,
                Content = dto.Content,
                MediaUrl = dto.MediaUrl,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            return await _repository.AddAsync(post, cancellationToken);
        }

        public async Task UpdatePost(int postId, EventPostDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var post = await _repository.GetByIdAsync(postId, cancellationToken);
            if (post == null) throw new KeyNotFoundException("Post not found");

            post.Content = dto.Content;
            post.MediaUrl = dto.MediaUrl;
            post.EditedBy = userId;
            post.EditedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(post, cancellationToken);
        }

        public async Task<EventPostDto?> GetPostById(int postId, CancellationToken cancellationToken = default)
        {
            var post = await _repository.GetByIdAsync(postId, cancellationToken);
            if (post == null) return null;

            return new EventPostDto
            {
                PostId = post.PostId,
                CompanyId = post.CompanyId,
                BranchId = post.BranchId,
                EventId = post.EventId,
                UserId = post.UserId,
                Content = post.Content,
                MediaUrl = post.MediaUrl,
                CreatedAt = (DateTime)post.CreatedAt,
                CreatedBy = post.CreatedBy,
                EditedBy = post.EditedBy,
                EditedAt = post.EditedAt
            };
        }

        public async Task<IEnumerable<EventPostDto>> GetAllPosts(int eventId, CancellationToken cancellationToken = default)
        {
            var posts = await _repository.GetByEventAsync(eventId, cancellationToken);
            return posts.Select(post => new EventPostDto
            {
                PostId = post.PostId,
                CompanyId = post.CompanyId,
                BranchId = post.BranchId,
                EventId = post.EventId,
                UserId = post.UserId,
                Content = post.Content,
                MediaUrl = post.MediaUrl,
                CreatedAt = (DateTime)post.CreatedAt,
                CreatedBy = post.CreatedBy,
                EditedBy = post.EditedBy,
                EditedAt = post.EditedAt
            });
        }

        public async Task DeletePost(int postId, int userId, CancellationToken cancellationToken = default)
        {
            var post = await _repository.GetByIdAsync(postId, cancellationToken);
            if (post == null) throw new KeyNotFoundException("Post not found");

            await _repository.DeleteAsync(post, cancellationToken);
        }
    }
}
