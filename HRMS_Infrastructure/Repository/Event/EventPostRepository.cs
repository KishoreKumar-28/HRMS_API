using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Event;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repositories
{
    public class EventPostRepository : IEventPostRepo
    {
        private readonly HRMSDbContext _context;

        public EventPostRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<int> AddAsync(EventPost entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            await _context.EventPosts.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return entity.PostId;
        }

        public async Task<EventPost?> GetByIdAsync(int postId, CancellationToken cancellationToken = default)
        {
            return await _context.EventPosts
                .FirstOrDefaultAsync(x => x.PostId == postId, cancellationToken);
        }

        public async Task<List<EventPost>> GetByEventAsync(int eventId, CancellationToken cancellationToken = default)
        {
            return await _context.EventPosts
                .Where(x => x.EventId == eventId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateAsync(EventPost entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            _context.EventPosts.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(EventPost entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            _context.EventPosts.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
