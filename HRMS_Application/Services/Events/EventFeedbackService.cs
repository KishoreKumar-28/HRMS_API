using HRMS_Application.Interfaces.Event;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Event;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Events
{
    public class EventFeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepo _feedbackRepo;
        private readonly IUserManagement _userRepo; 

        public EventFeedbackService(IFeedbackRepo feedbackRepo, IUserManagement userRepo)
        {
            _feedbackRepo = feedbackRepo;
            _userRepo = userRepo;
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

            return await _feedbackRepo.AddAsync(entity, cancellationToken);
        }

        public async Task UpdateFeedback(int feedbackId, FeedbackDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _feedbackRepo.GetByIdAsync(feedbackId, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("Feedback not found");

            existing.Comments = dto.Comments;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _feedbackRepo.UpdateAsync(existing, cancellationToken);
        }

        public async Task DeleteFeedback(int feedbackId, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _feedbackRepo.GetByIdAsync(feedbackId, cancellationToken);
            if (existing == null)
                throw new KeyNotFoundException("Feedback not found");

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _feedbackRepo.UpdateAsync(existing, cancellationToken);
        }

        public async Task<FeedbackDto?> GetFeedbackById(int feedbackId, CancellationToken cancellationToken = default)
        {
            var f = await _feedbackRepo.GetByIdAsync(feedbackId, cancellationToken);
            if (f == null) return null;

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
