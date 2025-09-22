using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Event;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Event
{
    public class EventFeedbackRepository:IFeedbackRepo
    {
        private readonly HRMSDbContext _context;

        public EventFeedbackRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(EventFeedback entity, CancellationToken cancellationToken = default)
        {
            _context.EventFeedbacks.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.FeedbackId;
        }

        public async Task UpdateAsync(EventFeedback entity, CancellationToken cancellationToken = default)
        {
            _context.EventFeedbacks.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<EventFeedback?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.EventFeedbacks.FirstOrDefaultAsync(f => f.FeedbackId == id, cancellationToken);
        }

        public async Task<IEnumerable<EventFeedback>> GetByEventIdAsync(int eventId, CancellationToken cancellationToken = default)
        {
            return await _context.EventFeedbacks
                .Where(f => f.EventId == eventId && f.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<EventFeedback>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.EventFeedbacks
                .Where(f => f.UserId == userId && f.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task DeleteAsync(EventFeedback entity, CancellationToken cancellationToken = default)
        {
            _context.EventFeedbacks.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
