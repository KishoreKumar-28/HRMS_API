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
    public class EventGreetingRepository : IEventGreetingRepository
    {
        private readonly HRMSDbContext _db;

        public EventGreetingRepository(HRMSDbContext db) => _db = db;

        public async Task AddAsync(EventGreeting entity, CancellationToken ct = default)
        {
            _db.EventGreetings.Add(entity);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<List<EventGreeting>> GetSentGreetingsAsync(int senderId, Guid companyId, CancellationToken ct = default)
        {
            return await _db.EventGreetings
                .Include(g => g.Template).ThenInclude(t => t.EventsOption)
                .Include(g => g.RecipientUser)
                .Include(g => g.SenderUser)
                .Where(g => g.SenderUserId == senderId && g.CompanyId == companyId && g.IsActive)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<List<EventGreeting>> GetReceivedGreetingsAsync(int recipientId, Guid companyId, CancellationToken ct = default)
        {
            return await _db.EventGreetings
                .Include(g => g.Template).ThenInclude(t => t.EventsOption)
                .Include(g => g.SenderUser)
                .Include(g => g.RecipientUser)
                .Where(g => g.RecipientUserId == recipientId && g.CompanyId == companyId && g.IsActive)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync(ct);
        }
    }
}
