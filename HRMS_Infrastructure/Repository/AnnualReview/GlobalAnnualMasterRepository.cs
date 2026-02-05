using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.AnnualReview
{
    public class GlobalAnnualMasterRepository : IGlobalAnnualMasterRepository
    {
        private readonly HRMSDbContext _context;

        public GlobalAnnualMasterRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<GlobalAnnualMaster>> GetTabsAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var query = _context.GlobalAnnualMasters
                .Where(t => t.CompanyId == companyId && t.IsActive == true);

            if (id.HasValue)
            {
                query = query.Where(t => t.GlobalAnnualId == id.Value);
            }

            return await query.OrderBy(t => t.DisplayOrder).ToListAsync(ct);
        }

        public async Task AddTabAsync(GlobalAnnualMaster tab, CancellationToken ct)
        {
            await _context.GlobalAnnualMasters.AddAsync(tab, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateTabAsync(GlobalAnnualMaster tab, Guid companyId, CancellationToken ct)
        {
            if (tab.CompanyId != companyId)
                throw new UnauthorizedAccessException("Company mismatch.");

            _context.GlobalAnnualMasters.Update(tab);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteTabAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            var tab = await _context.GlobalAnnualMasters
                .FirstOrDefaultAsync(t => t.GlobalAnnualId == id && t.CompanyId == companyId, ct);

            if (tab != null)
            {
                tab.IsActive = false;
                tab.EditedBy = userId;
                tab.EditedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync(ct);
            }
        }
    }
}
