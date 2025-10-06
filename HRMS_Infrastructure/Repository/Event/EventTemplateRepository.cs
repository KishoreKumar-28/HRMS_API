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
    public class EventTemplateRepository : IEventTemplateRepository
    {
        private readonly HRMSDbContext _db;

        public EventTemplateRepository(HRMSDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(EventTemplate template, CancellationToken ct = default)
        {
            _db.EventTemplates.Add(template);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(EventTemplate template, CancellationToken ct = default)
        {
            _db.EventTemplates.Update(template);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<EventTemplate?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _db.EventTemplates
                .Include(t => t.CreatedByNavigation)
                .Include(t => t.EditedByNavigation)
                .Include(t => t.EventsOption)
                .FirstOrDefaultAsync(t => t.TemplateId == id && t.IsActive, ct);
        }

        public async Task<List<EventTemplate>> GetAllAsync(Guid companyId, short eventsOptionId, CancellationToken ct = default)
        {
            return await _db.EventTemplates
                .Include(t => t.CreatedByNavigation)
                .Include(t => t.EditedByNavigation)
                .Include(t => t.EventsOption)
                .Where(t => t.CompanyId == companyId && t.EventsOptionId == eventsOptionId && t.IsActive)
                .OrderBy(t => t.TemplateName)
                .ToListAsync(ct);
        }

        public async Task DeleteAsync(EventTemplate template, CancellationToken ct = default)
        {
            if (template == null) throw new ArgumentNullException(nameof(template));

            _db.EventTemplates.Update(template); // soft delete
            await _db.SaveChangesAsync(ct);
        }
    }
}
