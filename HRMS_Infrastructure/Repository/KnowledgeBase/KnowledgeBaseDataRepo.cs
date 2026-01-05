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
     Guid companyId,
     bool? isActive = true,
     string? sortOrder = "asc",
     CancellationToken ct = default)
        {
            // 1. Load KB Master hierarchy mapped to company
            var masterQuery = GetKnowledgeBaseMasterQueryable(
                companyId, null, null, isActive, sortOrder, ct);

            var allMasters = await masterQuery
                .AsNoTracking()
                .ToListAsync(ct);

            // 2. Load KB data for company
            var kbData = await _context.KnowledgeBaseData
                .AsNoTracking()
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .Include(d => d.Kb)
                    .ThenInclude(c => c.Company)
                .Where(d => d.Kb.CompanyId == companyId)
                .ToListAsync(ct);

            // 3. Build lookups
            var masterLookup = allMasters
                .GroupBy(m => m.ParentId ?? 0)
                .ToDictionary(g => g.Key, g => g.ToList());

            var configLookup = allMasters
                .ToDictionary(m => m.Kbid, m => m);

            var dataLookup = kbData
                .GroupBy(d => d.Kbid)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 4. Recursive hierarchy builder
            List<KnowledgeBaseDataGridDto> BuildHierarchy(int parentId)
            {
                if (!masterLookup.TryGetValue(parentId, out var masters))
                    return new List<KnowledgeBaseDataGridDto>();

                return masters.Select(master =>
                {
                    // Get KB data mapped to this KB
                    var files = dataLookup.TryGetValue(master.Kbid, out var f)
                        ? f
                        : new List<KnowledgeBaseDatum>();

                    var firstFile = files.FirstOrDefault();

                    return new KnowledgeBaseDataGridDto
                    {
                        KBId = master.Kbid,
                        ModuleName = master.ModuleName,
                        Description = master.Description,
                        ParentId = master.ParentId,
                        ParentModuleName = master.Parent?.ModuleName ?? "",

                        CompanyId = master.CompanyId,
                        CompanyName = master.Company?.Name,

                        FileName = firstFile?.FileName,
                        FileUrl = firstFile?.FileUrl,

                        CreatedByName =
                            firstFile?.CreatedByNavigation?.UserName
                            ?? master.CreatedByNavigation?.UserName
                            ?? "",

                        CreatedAt =
                            firstFile?.CreatedAt
                            ?? master.CreatedAt,

                        EditedByName =
                            firstFile?.EditedByNavigation?.UserName,

                        EditedAt =
                            firstFile?.EditedAt,

                        ChildKBDataDtos = BuildHierarchy(master.Kbid)
                    };
                }).ToList();
            }

            // 5. Start from root
            return BuildHierarchy(0);
        }



        public IQueryable<KnowledgeBaseMaster> GetKnowledgeBaseMasterQueryable(Guid companyId,
           string? searchText = null,
           int? parentId = null,
           bool? isActive = true,
           string? sortOrder = "asc",
           CancellationToken ct = default)
        {
            var query = _context.KnowledgeBaseMasters
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .AsQueryable();

            query = query.Where(d => d.CompanyId == companyId);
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

        public async Task<KnowledgeBaseDatum?> GetByKbConfigId(int kbId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseData
                .Where(c => c.Kbid == kbId).FirstOrDefaultAsync(ct);
        }

        //public async Task<List<long>> GetActiveKbConfigIdsByCompanyIdAsync(Guid companyId, CancellationToken ct)
        //{
        //    return await _context.KnowledgeBaseConfigs
        //        .AsNoTracking()
        //        .Where(c => c.CompanyId == companyId)
        //        .Select(c => c.KbconfigId)
        //        .ToListAsync(ct);
        //}

        public async Task<List<int>> GetActiveKbConfigIdsByCompanyIdAsync(Guid companyId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseMasters
                .Where(c => c.CompanyId == companyId)
                .Select(c => c.Kbid)
                .ToListAsync(ct);
        }
    }
}
