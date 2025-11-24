using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserOnboarding
{
    public class DocumentTypeMasterRepo : IDocumentTypeMaster
    {
        private readonly HRMSDbContext _context;
        private readonly IAuditRepository _auditRepository;

        public DocumentTypeMasterRepo(HRMSDbContext context, IAuditRepository auditRepository)
        {
            _context = context;
            _auditRepository = auditRepository;
        }
        public IQueryable<DocumentTypeMaster> GetDocumentTypeMastersIdQueryable(
            int? id = null,
            string? type = null,
            CancellationToken ct = default)
        {
            var query = _context.DocumentTypeMasters
                .AsNoTracking()
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .AsQueryable();

            if (id.HasValue)
                query = query.Where(d => d.DocumentTypeMasterId == id);
           
            if (!string.IsNullOrWhiteSpace(type))
            {
                var normalizedType = type.Trim().ToUpper();

                query = query.Where(d =>
                    d.Type != null &&
                    d.Type.ToUpper() == normalizedType);
            }
            return query;
        }

        public IQueryable<DocumentTypeMaster> GetDocumentTypeMastersQueryable(
            string? searchText = null,
            string? type = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = _context.DocumentTypeMasters
                .AsNoTracking()
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .AsQueryable();

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(d => d.DocumentTypeMasterName.ToLower().Contains(searchText.ToLower()));
            if (!string.IsNullOrWhiteSpace(type))
            {
                var normalizedType = type.Trim().ToUpper();

                query = query.Where(d =>
                    d.Type != null &&
                    d.Type.ToUpper() == normalizedType);
            }
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(d => d.DocumentTypeMasterName)
                : query.OrderBy(d => d.DocumentTypeMasterName);

            return query;
        }
        public IQueryable<DocumentTypeMaster> GetDocumentTypeMastersTypeQueryable(
            string? type = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = _context.DocumentTypeMasters
                .AsNoTracking()
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .AsQueryable();

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(type))
            {
                var normalizedType = type.Trim().ToUpper();

                query = query.Where(d =>
                    d.Type != null &&
                    d.Type.ToUpper() == normalizedType);
            }


            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(d => d.DocumentTypeMasterName)
                : query.OrderBy(d => d.DocumentTypeMasterName);

            return query;
        }


        public async Task<IEnumerable<DocumentTypeMasterLoadDto>> GetAllDocumentTypeMastersAsync(string? type = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = GetDocumentTypeMastersQueryable(null,type, isActive, sortOrder, ct);

            return await query.Select(d => new DocumentTypeMasterLoadDto
            {
                DocumentTypeMasterId = d.DocumentTypeMasterId,
                DocumentTypeMasterName = d.DocumentTypeMasterName,
                IsActive = d.IsActive,
                CreatedAt = d.CreatedAt,
                EditedAt = d.EditedAt,
                ReasonId = d.ReasonId
            }).ToListAsync(ct);
        }

        public async Task<DocumentTypeMaster?> GetDocumentTypeMasterByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            return await _context.DocumentTypeMasters
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .FirstOrDefaultAsync(d => d.DocumentTypeMasterId == id, ct);
        }

        public async Task<int> CreateDocumentTypeMasterAsync(
            DocumentTypeMaster entity,
            CancellationToken ct = default)
        {
            _context.DocumentTypeMasters.Add(entity);
            await _context.SaveChangesAsync(ct);

            return entity.DocumentTypeMasterId;
        }

        public async Task UpdateDocumentTypeMasterAsync(
            DocumentTypeMaster entity,
            CancellationToken ct = default)
        {
            _context.DocumentTypeMasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<DocumentTypeMaster?> GetByNameAsync(string name, CancellationToken ct)
        {
            return await _context.DocumentTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DocumentTypeMasterName.ToLower() == name.ToLower(), ct);
        }



    }
}
