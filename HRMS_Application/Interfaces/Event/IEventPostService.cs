using HRMS_Domain.Models.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Event
{
    public interface IEventPostService
    {
        Task<int> CreatePost(EventPostDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdatePost(int postId, EventPostDto dto, int userId, CancellationToken cancellationToken = default);
        Task<EventPostDto?> GetPostById(int postId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EventPostDto>> GetAllPosts(int eventId, CancellationToken cancellationToken = default);
        Task DeletePost(int postId, int userId, CancellationToken cancellationToken = default);
    }
}
