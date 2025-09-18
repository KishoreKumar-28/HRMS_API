using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Event
{
    public interface IFeedbackRepo
    {
        Task<int> AddAsync(EventFeedback entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(EventFeedback entity, CancellationToken cancellationToken = default);
        Task<EventFeedback?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<EventFeedback>> GetByEventIdAsync(int eventId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EventFeedback>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task DeleteAsync(EventFeedback entity, CancellationToken cancellationToken = default);
    }
}
