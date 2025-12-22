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
            // 1. Load KB Master hierarchy items
            var masterQuery = GetKnowledgeBaseMasterQueryable(null, null, isActive, sortOrder, ct);
            var allMasters = await masterQuery.ToListAsync(ct);

            // 2. Load company-level KB configuration (if company is provided)
            var companyConfigs = await _context.KnowledgeBaseConfigs
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.Company)
                .Where(c => companyId == null || c.CompanyId == companyId)
                .ToListAsync(ct);

            var kbData = await _context.KnowledgeBaseData
    .Include(d => d.CreatedByNavigation)
    .Include(d => d.EditedByNavigation)
    .Include(d => d.Kbconfig)
        .ThenInclude(c => c.Company)
    .Where(d => companyId == null || d.Kbconfig.Company.CompanyId == companyId)
    .ToListAsync(ct);

            // 3. Build dictionary for quick lookup
            var configLookup = companyConfigs.ToDictionary(
                c => c.KbconfigId,
                c => c
            );
            var dataLookup = kbData
    .GroupBy(d => d.KbconfigId)
    .ToDictionary(g => g.Key, g => g.ToList());

            // 4. Build KB Master lookup for hierarchy
            var masterLookup = allMasters
                .GroupBy(m => m.ParentId ?? 0)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 5. Recursive hierarchy mapping
            List<KnowledgeBaseDataGridDto> BuildHierarchy(int parentId)
            {
                if (!masterLookup.ContainsKey(parentId))
                    return new List<KnowledgeBaseDataGridDto>();

                return masterLookup[parentId]
                    .Select(master =>
                    {
                        // Find config record for this KBId & company
                        

                        var config = companyConfigs.FirstOrDefault(c => c.Kbid == master.Kbid);

                        // Get KB data rows for this config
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

                            CompanyId = config?.CompanyId,
                            CompanyName = config?.Company?.Name,

                            FileName = firstFile?.FileName,
                            FileUrl = firstFile?.FileUrl,

                            CreatedByName = firstFile?.CreatedByNavigation?.UserName
                                ?? config?.CreatedByNavigation?.UserName
                                ?? master.CreatedByNavigation?.UserName
                                ?? "",

                            CreatedAt = firstFile?.CreatedAt
                            ?? config?.CreatedAt
                            ?? master.CreatedAt,

                            EditedByName = firstFile?.EditedByNavigation?.UserName,
                            EditedAt = firstFile?.EditedAt,

                            ChildKBDataDtos = BuildHierarchy(master.Kbid)
                        };
                    })
                    .ToList();
            }

            // Start from root (ParentId = null => mapped to 0)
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
