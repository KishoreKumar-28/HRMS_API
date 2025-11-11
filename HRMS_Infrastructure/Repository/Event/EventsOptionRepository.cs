using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Event;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Event
{
    public class EventsOptionRepository : IEventsOptionRepository
    {
        private readonly HRMSDbContext _db;

        public EventsOptionRepository(HRMSDbContext db)
        {
            _db = db;
        }
        public async Task AddAsync(EventsOption option, CancellationToken ct = default)
        {
            _db.EventsOptions.Add(option);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(EventsOption option, CancellationToken ct = default)
        {
            if (option == null)
                throw new ArgumentNullException(nameof(option));

            _db.EventsOptions.Update(option);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<EventsOption?> GetByIdAsync(short id, CancellationToken ct = default)
        {
            return await _db.EventsOptions.Include(e => e.CreatedByNavigation).Include(e => e.EditedByNavigation)
                .FirstOrDefaultAsync(e => e.EventsOptionId == id && e.IsActive, ct);
        }

        public async Task<List<EventsOption>> GetAllAsync()
        {
            return await _db.EventsOptions
                .Include(e => e.CreatedByNavigation)
                .Include(e => e.EditedByNavigation)
                .Where(e => e.IsActive)
                .OrderBy(e => e.EventOptionName)
                .ToListAsync();
        }


        public async Task DeleteAsync(EventsOption option, CancellationToken ct = default)
        {
            if (option == null)
                throw new ArgumentNullException(nameof(option));

            _db.EventsOptions.Update(option); 
            await _db.SaveChangesAsync(ct);
        }
        

    }
}
