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
    public class PreOfferMasterRepo : IPreOfferMasterRepo
    {
        private readonly HRMSDbContext _context;

        public PreOfferMasterRepo(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PreofferTemplate>> GetPreofferTemplatesAsync(short? id, Guid companyId, short? branchId, CancellationToken ct = default)
        {
            var query = _context.PreofferTemplates
                .Where(p => p.IsActive && p.CompanyId == companyId)
                .AsQueryable();

            if (id.HasValue && id.Value > 0)
                query = query.Where(p => p.PreofferId == id.Value);

            if (branchId.HasValue && branchId.Value > 0)
                query = query.Where(p => p.BranchId == branchId.Value);

            return await query.OrderBy(p => p.TemplateName).ToListAsync(ct);
        }

        public async Task<PreofferTemplate?> GetByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.PreofferTemplates.FindAsync(new object[] { id }, ct);
        }

        public async Task<PreofferTemplate> AddAsync(PreofferTemplate template, CancellationToken ct = default)
        {
            await _context.PreofferTemplates.AddAsync(template, ct);
            await _context.SaveChangesAsync(ct);
            return template;
        }

        public async Task UpdateAsync(PreofferTemplate template, CancellationToken ct = default)
        {
            _context.PreofferTemplates.Update(template);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(PreofferTemplate template, CancellationToken ct = default)
        {
            _context.PreofferTemplates.Update(template);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<PreofferTemplate?> GetActiveTemplateAsync(Guid companyId, short branchId, CancellationToken ct = default)
        {
            if (companyId == Guid.Empty) return null;

            return await _context.PreofferTemplates
                .AsNoTracking()
                .Where(t => t.CompanyId == companyId && t.BranchId == branchId && t.IsActive)
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefaultAsync(ct);
        }
    }

}
