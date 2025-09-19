using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging; 
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Event;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System.Text.Json;

namespace HRMS_Application.Services.Events
{
    public class EventFeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepo _feedbackRepo;
        private readonly IUserManagement _userRepo;
        private readonly IEventAuditLogRepo _auditRepo;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public EventFeedbackService(
            IFeedbackRepo feedbackRepo,
            IUserManagement userRepo,
            IEventAuditLogRepo auditRepo)
        {
            _feedbackRepo = feedbackRepo;
            _userRepo = userRepo;
            _auditRepo = auditRepo;
        }

        public async Task<int> CreateFeedback(FeedbackDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepo.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            var entity = new EventFeedback
            {
                EventId = dto.EventId,
                UserId = userId,
                CompanyId = user.CompanyId,
                BranchId = (short)user.BranchId,
                Comments = dto.Comments,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _feedbackRepo.AddAsync(entity, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "EventFeedback",
                EntityId = entity.FeedbackId,
                Action = "CREATE",
                Changes = JsonSerializer.Serialize(dto, JsonOpts),
                UserId = userId,
                CompanyId = entity.CompanyId,
                BranchId = (short)entity.BranchId
            }, cancellationToken);

            AppLogger.Info($"[Service] Feedback {entity.FeedbackId} created for Event={dto.EventId} by User={userId}");

            return entity.FeedbackId;
        }

        public async Task UpdateFeedback(int feedbackId, FeedbackDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _feedbackRepo.GetByIdAsync(feedbackId, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("Feedback not found");

            var oldData = JsonSerializer.Serialize(existing, JsonOpts);

            existing.Comments = dto.Comments;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _feedbackRepo.UpdateAsync(existing, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "EventFeedback",
                EntityId = feedbackId,
                Action = "UPDATE",
                Changes = JsonSerializer.Serialize(new { Old = oldData, New = dto }, JsonOpts),
                UserId = userId,
                CompanyId = existing.CompanyId,
                BranchId = (short)existing.BranchId
            }, cancellationToken);

            AppLogger.Info($"[Service] Feedback {feedbackId} updated by User={userId}");
        }

        public async Task DeleteFeedback(int feedbackId, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _feedbackRepo.GetByIdAsync(feedbackId, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("Feedback not found");

            var oldData = JsonSerializer.Serialize(existing, JsonOpts);

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _feedbackRepo.UpdateAsync(existing, cancellationToken);

            await _auditRepo.AddAsync(new EventAuditLog
            {
                EntityType = "EventFeedback",
                EntityId = feedbackId,
                Action = "DELETE",
                Changes = JsonSerializer.Serialize(new { Old = oldData }, JsonOpts),
                UserId = userId,
                CompanyId = existing.CompanyId,
                BranchId = (short)existing.BranchId
            }, cancellationToken);

            AppLogger.Info($"[Service] Feedback {feedbackId} deleted by User={userId}");
        }

        public async Task<FeedbackDto?> GetFeedbackById(int feedbackId, CancellationToken cancellationToken = default)
        {
            var f = await _feedbackRepo.GetByIdAsync(feedbackId, cancellationToken);
            if (f == null) return null;

            AppLogger.Info($"[Service] Feedback {feedbackId} retrieved");

            return new FeedbackDto
            {
                FeedbackId = f.FeedbackId,
                EventId = f.EventId,
                UserId = f.UserId,
                Comments = f.Comments,
                CreatedAt = f.CreatedAt,
                CompanyId = f.CompanyId,
                BranchId = f.BranchId
            };
        }

        public async Task<IEnumerable<FeedbackDto>> GetFeedbacksByEvent(int eventId, CancellationToken cancellationToken = default)
        {
            var entities = await _feedbackRepo.GetByEventIdAsync(eventId, cancellationToken);

            AppLogger.Info($"[Service] Feedbacks retrieved for Event={eventId} (Count={entities.Count()})");

            return entities.Select(f => new FeedbackDto
            {
                FeedbackId = f.FeedbackId,
                EventId = f.EventId,
                UserId = f.UserId,
                Comments = f.Comments,
                CreatedAt = f.CreatedAt,
                CompanyId = f.CompanyId,
                BranchId = f.BranchId
            });
        }

        public async Task<IEnumerable<FeedbackDto>> GetFeedbacksByUser(int userId, CancellationToken cancellationToken = default)
        {
            var entities = await _feedbackRepo.GetByUserIdAsync(userId, cancellationToken);

            AppLogger.Info($"[Service] Feedbacks retrieved by User={userId} (Count={entities.Count()})");

            return entities.Select(f => new FeedbackDto
            {
                FeedbackId = f.FeedbackId,
                EventId = f.EventId,
                UserId = f.UserId,
                Comments = f.Comments,
                CreatedAt = f.CreatedAt,
                CompanyId = f.CompanyId,
                BranchId = f.BranchId
            });
        }
    }
}
