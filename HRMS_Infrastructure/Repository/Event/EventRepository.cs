using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Events;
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
    public class EventRepository: IEventRepo
    {

        private readonly HRMSDbContext _context;

        public EventRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddEvent(HRMS_Domain.Models.Entity.Event entity, CancellationToken cancellationToken = default)
        {
            await _context.Events.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateEvent(HRMS_Domain.Models.Entity.Event entity, CancellationToken cancellationToken = default)
        {
            _context.Events.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<HRMS_Domain.Models.Entity.Event?> GetEventById(int eventId, CancellationToken cancellationToken = default)
        {
            return await _context.Events
                .FirstOrDefaultAsync(e => e.EventId == eventId, cancellationToken);
        }

        public async Task<IEnumerable<HRMS_Domain.Models.Entity.Event>> GetAllEvents(
       Guid? companyIdToFetch, bool? isActive, string? title, short? branchIdToFetch, int? createdByUserId, CancellationToken cancellationToken = default)
        {
            var query = _context.Events.AsQueryable();

            // If companyIdToFetch is provided, filter by CompanyId
            if (companyIdToFetch.HasValue)
            {
                query = query.Where(e => e.CompanyId.Contains(companyIdToFetch.Value));
            }

            // If branchIdToFetch is provided, filter by BranchId
            if (branchIdToFetch.HasValue)
            {
                query = query.Where(e => e.BranchId.Contains(branchIdToFetch.Value));
            }

            // Apply isActive filter if provided
            if (isActive.HasValue)
            {
                query = query.Where(e => (e.IsActive ?? true) == isActive.Value);
            }

            // Apply title filter if provided
            if (!string.IsNullOrWhiteSpace(title))
            {
                query = query.Where(e => e.Title.Contains(title)); // Title is typically a string, 'Contains' is fine here
            }

            // If the user is HR, filter events by createdByUserId to ensure HR sees only their created events
            if (createdByUserId.HasValue)
            {
                query = query.Where(e => e.CreatedBy == createdByUserId.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }




        public async Task DeleteEvent(int eventId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Events.FirstOrDefaultAsync(e => e.EventId == eventId, cancellationToken);
            if (entity != null)
            {
                _context.Events.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<List<VwWhatsNew>> GetEventsByCompanyAndBranchAsync(Guid companyId, short branchId, CancellationToken ct = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(companyId));

            if (branchId <= 0)
                throw new ArgumentException("BranchId is required and must be greater than zero.", nameof(branchId));

            return await _context.Set<VwWhatsNew>()
                .Where(x => x.CompanyId == companyId && x.BranchId == branchId)
                .AsNoTracking()
                .ToListAsync(ct);
        }


        public async Task<VwWhatsNew?> GetEventByUserAsync(int userId, string section, Guid companyId, CancellationToken ct = default)
        {
            return await _context.Set<VwWhatsNew>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId
                                       && x.Section == section
                                       && x.CompanyId == companyId, ct);
        }


        // what's new you leave report 
        public async Task<List<WhatsNewLeaveReportDto>> GetLeaveReportByUserAsync(int userId, CancellationToken ct = default)
        {
            var query =
            from le in _context.LeaveEntitlements
            join lt in _context.LeaveTypes on le.LeaveTypeId equals lt.LeaveTypeId
            join u in _context.Users on le.EmpId equals u.UserId
            where le.EmpId == userId && le.IsActive == true && lt.IsActive == true && u.IsActive == true
            select new WhatsNewLeaveReportDto
            {
                LeaveTypeName = lt.LeaveTypeName,
                TotalAllocated = le.TotalAllocated,
                TotalUsed = le.TotalUsed,
                UserId = u.UserId,
                UserName = u.UserName
            };

            return await query.AsNoTracking().ToListAsync(ct);
        }

    }
}
