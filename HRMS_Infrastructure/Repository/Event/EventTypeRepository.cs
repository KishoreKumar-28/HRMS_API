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
    public class EventTypeRepository : IEventTypeRepo
    {
        private readonly HRMSDbContext _context;

        public EventTypeRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<short> AddAsync(EventType entity, CancellationToken cancellationToken = default)
        {
            await _context.EventTypes.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.EventTypeId;
        }

        public async Task UpdateAsync(EventType entity, CancellationToken cancellationToken = default)
        {
            _context.EventTypes.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<EventType?> GetByIdAsync(short id, CancellationToken cancellationToken = default)
        {
            return await _context.EventTypes.FirstOrDefaultAsync(x => x.EventTypeId == id, cancellationToken);
        }

        public async Task<IEnumerable<EventType>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.EventTypes
                .Where(x => x.CompanyId == companyId && x.IsActive)
                .OrderBy(x => x.EventName)
                .ToListAsync(cancellationToken);
        }

        public async Task DeleteAsync(EventType entity, CancellationToken cancellationToken = default)
        {
            _context.EventTypes.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
