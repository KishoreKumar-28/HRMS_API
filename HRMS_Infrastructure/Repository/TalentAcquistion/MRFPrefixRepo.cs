using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.TalentAcquistion
{
    public class MRFPrefixRepo : IMRFPrefixRepo
    {
        private readonly HRMSDbContext _context;

        public MRFPrefixRepo(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreatePrefixAsync(MrfPrefixMaster entity, CancellationToken ct)
        {
            _context.MrfPrefixMasters.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity.PrefixId;
        }

        public async Task UpdatePrefixAsync(MrfPrefixMaster entity, CancellationToken ct)
        {
            _context.MrfPrefixMasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeletePrefixAsync(int prefixId, int userId, CancellationToken ct)
        {
            var entity = await _context.MrfPrefixMasters.FindAsync(new object[] { prefixId }, ct)
                ?? throw new KeyNotFoundException($"PrefixId {prefixId} not found.");

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            _context.MrfPrefixMasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<MrfPrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct)
            => await _context.MrfPrefixMasters.FindAsync(new object[] { prefixId }, ct);

        public async Task<bool> ExistsPrefixAsync(string prefix, Guid companyId, CancellationToken ct)
            => await _context.MrfPrefixMasters.AnyAsync(p => p.Prefix == prefix && p.CompanyId == companyId, ct);

        public async Task<PagedResult<MrfPrefixLoadDto>> GetPrefixesPagedAsync(
            string? searchText, Guid? companyId, bool? isActive, int? pageNo, int? pageSize, CancellationToken ct)
        {
            var query = _context.MrfPrefixMasters.AsQueryable();

            if (companyId.HasValue)
                query = query.Where(p => p.CompanyId == companyId.Value);
            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);
            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(p => p.Prefix.Contains(searchText));

            var totalCount = await query.CountAsync(ct);

            if (pageNo.HasValue && pageSize.HasValue)
                query = query.Skip((pageNo.Value - 1) * pageSize.Value).Take(pageSize.Value);

            var items = await query.OrderByDescending(x => x.PrefixId)
                .Select(p => new MrfPrefixLoadDto
                {
                    PrefixId = p.PrefixId,
                    Prefix = p.Prefix,
                    CompanyId = p.CompanyId,
                    Sequence = p.Sequence,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    EditedAt = p.EditedAt
                }).ToListAsync(ct);

            return new PagedResult<MrfPrefixLoadDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        // ✅ Added: Update Sequence for MRF Prefix (same as Employee Prefix)
        public async Task UpdateSequenceAsync(Guid companyId, int sequence, int loggedUser, CancellationToken ct = default)
        {
            // Find prefix record for this company
            var prefixMaster = await _context.MrfPrefixMasters
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.IsActive==true, ct);

            if (prefixMaster == null)
                throw new KeyNotFoundException($"MRFPrefixMaster not found for CompanyId {companyId}.");

            // Update the sequence
            prefixMaster.Sequence = sequence;
            prefixMaster.EditedAt = DateTime.UtcNow;
            prefixMaster.EditedBy = loggedUser;

            _context.MrfPrefixMasters.Update(prefixMaster);
            await _context.SaveChangesAsync(ct);
        }

        // ✅ Optional: Get Prefixes (non-paged) for use during MRF creation
        public async Task<IEnumerable<MrfPrefixLoadDto>> GetPrefixesAsync(
            Guid? companyId = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = _context.MrfPrefixMasters.AsQueryable();

            if (companyId.HasValue)
                query = query.Where(p => p.CompanyId == companyId.Value);
            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(p => p.Prefix)
                : query.OrderBy(p => p.Prefix);

            return await query
                .Select(p => new MrfPrefixLoadDto
                {
                    PrefixId = p.PrefixId,
                    Prefix = p.Prefix,
                    CompanyId = p.CompanyId,
                    Sequence = p.Sequence,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    EditedAt = p.EditedAt
                })
                .ToListAsync(ct);
        }
    }
}
