using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.TalentAcquistion
{
    public class InterviewModeRepository : InterviewModeRepo
    {
        private readonly HRMSDbContext _context;

        public InterviewModeRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InterviewMode>> GetInterviewModesAsync(
            int? id,
            string? name,
            bool? isActive,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = _context.InterviewModes.AsQueryable();

            if (id.HasValue)
                query = query.Where(i => i.InterviewModeId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(i => i.InterviewModeName.Contains(name));

            if (isActive.HasValue)
                query = query.Where(i => i.Isactive == isActive.Value);
            else
                query = query.Where(i => i.Isactive == true); // Default active only

            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(i => i.InterviewModeName)
                : query.OrderBy(i => i.InterviewModeName);

            return await query.ToListAsync(ct);
        }

        public async Task<InterviewMode?> GetInterviewModeByIdAsync(int id, CancellationToken ct)
        {
            return await _context.InterviewModes.FindAsync(new object[] { id }, ct);
        }

        public async Task<InterviewMode> AddInterviewModeAsync(InterviewMode entity, CancellationToken ct)
        {
            await _context.InterviewModes.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateInterviewModeAsync(InterviewMode entity, CancellationToken ct)
        {
            _context.InterviewModes.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        //public async Task<bool> IsInterviewModeUsedAsync(int id, CancellationToken ct)
        //{
        //    return await _context.Interviews.AnyAsync(i => i.InterviewType == id && i.IsActive, ct);
        //}
    }
}
