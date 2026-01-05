using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.KnowledgeBase;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.KnowledgeBase
{
    public class KnowledgeBaseConfigRepo:IKnowledgeBaseConfigRepo
    {
        private readonly HRMSDbContext _context;
        public KnowledgeBaseConfigRepo(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<long> CreateKnowledgeBaseConfigAsync(KnowledgeBaseConfig entity, CancellationToken ct)
        {
            _context.KnowledgeBaseConfigs.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity.KbconfigId;
        }
        public async Task UpdateKnowledgeBaseConfigAsync(KnowledgeBaseConfig entity, CancellationToken ct)
        {
            _context.KnowledgeBaseConfigs.Update(entity);
            await _context.SaveChangesAsync(ct);

        }
        public async Task<List<KnowledgeBaseConfigGridDto>> GetAllKnowledgeBaseConfigAsync(
     Guid? companyId = null,
     bool? isActive = true,
     string? sortOrder = "asc",
     CancellationToken ct = default)
        {
            // 1. Load KB Master data
            var masterQuery = GetKnowledgeBaseMasterQueryable(null, null, isActive, sortOrder, ct);
            var allMasters = await masterQuery.ToListAsync(ct);

            // 2. Load company configs ONLY if companyId is provided
            List<KnowledgeBaseConfig> companyConfigs = new();

            if (companyId.HasValue)
            {
                companyConfigs = await _context.KnowledgeBaseConfigs
                    .AsNoTracking()
                    .Include(c => c.CreatedByNavigation)
                    .Include(c => c.EditedByNavigation)
                    .Include(c => c.Company)
                    .Where(c => c.CompanyId == companyId.Value)
                    .ToListAsync(ct);
            }

            // 3. Determine allowed KB IDs
            var allowedKbIds = companyId.HasValue
                ? companyConfigs.Select(c => c.Kbid).Distinct().ToHashSet()
                : allMasters.Select(m => m.Kbid).ToHashSet();

            // 4. Filter masters based on company mapping
            var filteredMasters = allMasters
                .Where(m => allowedKbIds.Contains(m.Kbid))
                .ToList();

            // 5. Build hierarchy lookup from filtered masters
            var masterLookup = filteredMasters
                .GroupBy(m => m.ParentId ?? 0)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 6. Recursive hierarchy builder
            List<KnowledgeBaseConfigGridDto> BuildHierarchy(int parentId)
            {
                if (!masterLookup.ContainsKey(parentId))
                    return new List<KnowledgeBaseConfigGridDto>();

                return masterLookup[parentId]
                    .Select(master =>
                    {
                        var config = companyId.HasValue
                            ? companyConfigs.FirstOrDefault(c => c.Kbid == master.Kbid)
                            : null;

                        return new KnowledgeBaseConfigGridDto
                        {
                            KBId = master.Kbid,
                            ModuleName = master.ModuleName,
                            Description = master.Description,
                            ParentId = master.ParentId,
                            ParentModuleName = master.Parent?.ModuleName ?? "",

                            CompanyId = companyId.HasValue ? config?.CompanyId : null,
                            CompanyName = companyId.HasValue ? config?.Company?.Name : null,

                            CreatedByName = companyId.HasValue
                                ? config?.CreatedByNavigation?.UserName
                                  ?? master.CreatedByNavigation?.UserName
                                  ?? ""
                                : master.CreatedByNavigation?.UserName ?? "",

                            CreatedAt = companyId.HasValue
                                ? config?.CreatedAt ?? master.CreatedAt
                                : master.CreatedAt,

                            EditedByName = companyId.HasValue
                                ? config?.EditedByNavigation?.UserName
                                : null,

                            EditedAt = companyId.HasValue
                                ? config?.EditedAt
                                : null,

                            ChildKBMasterDtos = BuildHierarchy(master.Kbid)
                        };
                    })
                    .ToList();
            }

            // 7. Start hierarchy
            return BuildHierarchy(0);
        }



        public IQueryable<KnowledgeBaseMaster> GetKnowledgeBaseMasterQueryable(
           string? searchText = null,
           int? parentId = null,
           bool? isActive = true,
           string? sortOrder = "asc",
           CancellationToken ct = default)
        {
            var query = _context.KnowledgeBaseMasters
                .AsNoTracking()
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .AsQueryable();

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            if (parentId.HasValue)
                query = query.Where(d => d.ParentId == parentId);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var normalizedType = searchText.Trim().ToLower();

                query = query.Where(d =>
                    d.ModuleName != null &&
                    d.ModuleName.ToLower().Contains(normalizedType));
            }


            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(d => d.ModuleName)
                : query.OrderBy(d => d.ModuleName);

            return query;
        }

        public async Task<bool> GetByCompanyKbIdExists(Guid companyId, int kbId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseConfigs
                .AsNoTracking()
                .AnyAsync(c => c.CompanyId == companyId && c.Kbid == kbId);
        }
        public async Task<KnowledgeBaseConfig?> GetByCompanyKbId(Guid companyId,int kbId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseConfigs
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && c.Kbid==kbId && c.IsActive==true).FirstOrDefaultAsync(ct);
        }

        public async Task<KnowledgeBaseConfig?> GetByCompanyKbIdInActive(Guid companyId, int kbId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseConfigs
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && c.Kbid == kbId && c.IsActive == false).FirstOrDefaultAsync(ct);
        }

        public async Task<List<int>> GetActiveKbIdsByCompanyIdAsync(Guid companyId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseConfigs
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId)
                .Select(c => c.Kbid)
                .ToListAsync(ct);
        }

    }
}
