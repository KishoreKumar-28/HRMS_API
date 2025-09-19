using HRMS_Domain.Models.DTOs.Events;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Event
{
    public interface IFeedbackService
    {
        Task<int> CreateFeedback(FeedbackDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateFeedback(int feedbackId, FeedbackDto dto, int userId, CancellationToken cancellationToken = default);
        Task DeleteFeedback(int feedbackId, int userId, CancellationToken cancellationToken = default);
        Task<FeedbackDto?> GetFeedbackById(int feedbackId, CancellationToken cancellationToken = default);
        Task<IEnumerable<FeedbackDto>> GetFeedbacksByEvent(int eventId, CancellationToken cancellationToken = default);
        Task<IEnumerable<FeedbackDto>> GetFeedbacksByUser(int userId, CancellationToken cancellationToken = default);
    }
}
