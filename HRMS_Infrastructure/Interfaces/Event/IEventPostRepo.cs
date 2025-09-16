using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Event
{
    public interface IEventPostRepo
    {
        Task<int> AddAsync(EventPost entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(EventPost entity, CancellationToken cancellationToken = default);
        Task<EventPost?> GetByIdAsync(int postId, CancellationToken cancellationToken = default);
        Task<List<EventPost>> GetByEventAsync(int eventId, CancellationToken cancellationToken = default);
        Task DeleteAsync(EventPost entity, CancellationToken cancellationToken = default);
    }
}
