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

        public async Task<IEnumerable<Interviewmode>> GetInterviewModesAsync(
            int? id,
            string? name,
            bool? isActive,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = _context.Interviewmodes.AsQueryable();

            if (id.HasValue)
                query = query.Where(i => i.Interviewmodeid == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(i => i.Interviewmodename.Contains(name));

            if (isActive.HasValue)
                query = query.Where(i => i.Isactive == isActive.Value);
            else
                query = query.Where(i => i.Isactive == true); // Default active only

            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(i => i.Interviewmodename)
                : query.OrderBy(i => i.Interviewmodename);

            return await query.ToListAsync(ct);
        }

        public async Task<Interviewmode?> GetInterviewModeByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Interviewmodes.FindAsync(new object[] { id }, ct);
        }

        public async Task<Interviewmode> AddInterviewModeAsync(Interviewmode entity, CancellationToken ct)
        {
            await _context.Interviewmodes.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateInterviewModeAsync(Interviewmode entity, CancellationToken ct)
        {
            _context.Interviewmodes.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        //public async Task<bool> IsInterviewModeUsedAsync(int id, CancellationToken ct)
        //{
        //    return await _context.Interviews.AnyAsync(i => i.InterviewType == id && i.IsActive, ct);
        //}
    }
}
