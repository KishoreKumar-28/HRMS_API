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
    public class KnowledgeBaseDataRepo:IKnowledgeBaseDataRepo
    {
        private readonly HRMSDbContext _context;
        public KnowledgeBaseDataRepo(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<long> CreateKnowledgeBaseDataAsync(KnowledgeBaseDatum entity, CancellationToken ct)
        {
            _context.KnowledgeBaseData.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity.KbdataId;
        }
        public async Task UpdateKnowledgeBaseDataAsync(KnowledgeBaseDatum entity, CancellationToken ct)
        {
            _context.KnowledgeBaseData.Update(entity);
            await _context.SaveChangesAsync(ct);

        }
        public async Task<List<KnowledgeBaseDataGridDto>> GetAllKnowledgeBaseDataAsync(
     Guid? companyId = null,
     bool? isActive = true,
     string? sortOrder = "asc",
     CancellationToken ct = default)
        {
            // 1. Load KB Master hierarchy
            var masterQuery = GetKnowledgeBaseMasterQueryable(null, null, isActive, sortOrder, ct);
            var allMasters = await masterQuery.ToListAsync(ct);

            // 2. Load company configs & KB data ONLY when companyId is provided
            List<KnowledgeBaseConfig> companyConfigs = new();
            List<KnowledgeBaseDatum> kbData = new();

            if (companyId.HasValue)
            {
                companyConfigs = await _context.KnowledgeBaseConfigs
                    .AsNoTracking()
                    .Include(c => c.CreatedByNavigation)
                    .Include(c => c.EditedByNavigation)
                    .Include(c => c.Company)
                    .Where(c => c.CompanyId == companyId.Value)
                    .ToListAsync(ct);

                kbData = await _context.KnowledgeBaseData
                    .AsNoTracking()
                    .Include(d => d.CreatedByNavigation)
                    .Include(d => d.EditedByNavigation)
                    .Include(d => d.Kbconfig)
                        .ThenInclude(c => c.Company)
                    .Where(d => d.Kbconfig.CompanyId == companyId.Value)
                    .ToListAsync(ct);
            }

            // 3. Determine allowed KB IDs
            var allowedKbIds = companyId.HasValue
                ? companyConfigs.Select(c => c.Kbid).Distinct().ToHashSet()
                : allMasters.Select(m => m.Kbid).ToHashSet();

            // 4. Filter masters
            var filteredMasters = allMasters
                .Where(m => allowedKbIds.Contains(m.Kbid))
                .ToList();

            // 5. Build lookups
            var masterLookup = filteredMasters
                .GroupBy(m => m.ParentId ?? 0)
                .ToDictionary(g => g.Key, g => g.ToList());

            var configLookup = companyConfigs
                .ToDictionary(c => c.Kbid, c => c);

            var dataLookup = kbData
                .GroupBy(d => d.KbconfigId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 6. Recursive hierarchy builder
            List<KnowledgeBaseDataGridDto> BuildHierarchy(int parentId)
            {
                if (!masterLookup.ContainsKey(parentId))
                    return new List<KnowledgeBaseDataGridDto>();

                return masterLookup[parentId]
                    .Select(master =>
                    {
                        var config = companyId.HasValue && configLookup.ContainsKey(master.Kbid)
                            ? configLookup[master.Kbid]
                            : null;

                        List<KnowledgeBaseDatum> files = new();
                        if (config != null && dataLookup.ContainsKey(config.KbconfigId))
                            files = dataLookup[config.KbconfigId];

                        var firstFile = files.FirstOrDefault();

                        return new KnowledgeBaseDataGridDto
                        {
                            KBId = master.Kbid,
                            KBCofigId = config?.KbconfigId ?? 0,
                            ModuleName = master.ModuleName,
                            Description = master.Description,
                            ParentId = master.ParentId,
                            ParentModuleName = master.Parent?.ModuleName ?? "",

                            CompanyId = companyId.HasValue ? config?.CompanyId : null,
                            CompanyName = companyId.HasValue ? config?.Company?.Name : null,

                            FileName = firstFile?.FileName,
                            FileUrl = firstFile?.FileUrl,

                            CreatedByName = companyId.HasValue
                                ? firstFile?.CreatedByNavigation?.UserName
                                  ?? config?.CreatedByNavigation?.UserName
                                  ?? master.CreatedByNavigation?.UserName
                                  ?? ""
                                : master.CreatedByNavigation?.UserName ?? "",

                            CreatedAt = companyId.HasValue
                                ? firstFile?.CreatedAt
                                  ?? config?.CreatedAt
                                  ?? master.CreatedAt
                                : master.CreatedAt,

                            EditedByName = companyId.HasValue
                                ? firstFile?.EditedByNavigation?.UserName
                                : null,

                            EditedAt = companyId.HasValue
                                ? firstFile?.EditedAt
                                : null,

                            ChildKBDataDtos = BuildHierarchy(master.Kbid)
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

        public async Task<KnowledgeBaseDatum?> GetByKbConfigId(long kbConfigId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseData
                .Where(c => c.KbconfigId == kbConfigId).FirstOrDefaultAsync(ct);
        }

        public async Task<List<long>> GetActiveKbConfigIdsByCompanyIdAsync(Guid companyId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseConfigs
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId)
                .Select(c => c.KbconfigId)
                .ToListAsync(ct);
        }
    }
}
