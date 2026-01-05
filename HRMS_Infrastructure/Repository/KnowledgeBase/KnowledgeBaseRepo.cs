using DocumentFormat.OpenXml.Office2010.Excel;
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
    public class KnowledgeBaseRepo:IKnowledgeBaseRepo
    {
        private readonly HRMSDbContext _context;
        public KnowledgeBaseRepo(HRMSDbContext context) 
        {
            _context = context;
        }

        public async Task<int> CreateKnowledgeBaseMasterAsync(KnowledgeBaseMaster entity, CancellationToken ct)
        {
            _context.KnowledgeBaseMasters.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity.Kbid;
        }

        public async Task<List<KnowledgeBaseMasterGridDto>> GetAllKnowledgeBaseMastersAsync(Guid companyId,
      string? searchText = null,
      int? parentId = null,
      bool? isActive = true,
      string? sortOrder = "asc",
      CancellationToken ct = default)
        {
            var query = GetKnowledgeBaseMasterQueryable(companyId,searchText, parentId, isActive, sortOrder, ct);

            var allItems = await query.ToListAsync(ct);

            // Normalize null ParentId to 0 to avoid null dictionary keys
            var lookup = allItems
                .GroupBy(x => x.ParentId ?? 0)
                .ToDictionary(x => x.Key, x => x.ToList());

            List<KnowledgeBaseMasterGridDto> BuildHierarchy(int pid)
            {
                if (!lookup.ContainsKey(pid))
                    return new List<KnowledgeBaseMasterGridDto>();

                return lookup[pid]
                    .Select(entity => new KnowledgeBaseMasterGridDto
                    {
                        KBId = entity.Kbid,
                        ModuleName = entity.ModuleName,
                        Description = entity.Description,
                        ParentId = entity.ParentId,
                        ParentModuleName = entity.Parent?.ModuleName ?? "",
                        CreatedByName = entity.CreatedByNavigation?.UserName ?? "",
                        CreatedAt = entity.CreatedAt,
                        EditedByName = entity.EditedByNavigation?.UserName ?? "",
                        EditedAt = entity.EditedAt,

                        ChildKBMasterDtos = BuildHierarchy(entity.Kbid)
                    })
                    .ToList();
            }

            // Start building from root (null mapped to 0)
            return BuildHierarchy(parentId ?? 0);
        }


        public async Task<KnowledgeBaseMaster?> GetKnowledgeBaseMasterByIdAsync(int kbId, CancellationToken ct)
        {
            return await _context.KnowledgeBaseMasters
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .FirstOrDefaultAsync(d => d.Kbid == kbId, ct);
        }

        public async Task UpdateKnowledgeBaseMasterAsync(KnowledgeBaseMaster entity, CancellationToken ct)
        {
            _context.KnowledgeBaseMasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public IQueryable<KnowledgeBaseMaster> GetKnowledgeBaseMasterQueryable(Guid companyId,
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
                .Include(d=>d.Company)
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

        public async Task<KnowledgeBaseMaster?> GetByNameAsync(
     string name,
     Guid companyId,
     CancellationToken ct)
        {
            return await _context.KnowledgeBaseMasters
                .AsNoTracking()
                .Where(m => EF.Functions.ILike(m.ModuleName, name))
                .Join(
                    _context.KnowledgeBaseConfigs.AsNoTracking(),
                    m => m.Kbid,
                    c => c.Kbid,
                    (m, c) => new { Master = m, Config = c }
                )
                .Where(x => x.Config.CompanyId == companyId)
                .Select(x => x.Master)
                .FirstOrDefaultAsync(ct);
        }

    }
}
