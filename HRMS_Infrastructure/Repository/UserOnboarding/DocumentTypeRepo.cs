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
using System.Xml.Linq;

namespace HRMS_Infrastructure.Repository.Masters
{
    public class DocumentTypeRepo : IDocumentType
    {
        private readonly HRMSDbContext _context;
        private readonly IAuditRepository _auditRepository;

        public DocumentTypeRepo(HRMSDbContext context, IAuditRepository auditRepository)
        {
            _context = context;
            _auditRepository = auditRepository;
        }

  
        public IQueryable<DocumentType> GetDocumentTypesQueryable(
            string? searchText = null,
            string? type = null,
            int? masterId = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = _context.DocumentTypes
                .AsNoTracking()
                .Include(x => x.DocumentTypeMaster)
                .Include(x => x.CreatedByNavigation)
                .Include(x => x.EditedByNavigation)
                .AsQueryable();

            if (masterId.HasValue)
                query = query.Where(d => d.DocumentTypeMasterId == masterId.Value);

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(d => d.DocumentTypeName.ToLower().Contains(searchText.ToLower()));

            if (!string.IsNullOrWhiteSpace(type))
            {
                var normalizedType = type.Trim().ToUpper();

                query = query.Where(d =>
                    d.DocumentTypeMaster.Type != null &&
                    d.DocumentTypeMaster.Type.ToUpper() == normalizedType);
            }
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(d => d.DocumentTypeName)
                : query.OrderBy(d => d.DocumentTypeName);

            return query;
        }

        
        public async Task<IEnumerable<DocumentTypeLoadDto>> GetAllDocumentTypesAsync(
            int? masterId = null,
            string? type = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = GetDocumentTypesQueryable(null,type, masterId, isActive, sortOrder, ct);

            return await query
                .Select(d => new DocumentTypeLoadDto
                {
                    DocumentTypeId = d.DocumentTypeId,
                    DocumentTypeName = d.DocumentTypeName,
                    DocumentTypeMasterId = d.DocumentTypeMasterId,
                    DocumentTypeMasterName = d.DocumentTypeMaster != null
                        ? d.DocumentTypeMaster.DocumentTypeMasterName
                        : string.Empty,
                    IsActive = d.IsActive,
                    CreatedAt = d.CreatedAt,
                    EditedAt = d.EditedAt,
                    ReasonId = d.ReasonId
                })
                .ToListAsync(ct);
        }

        public async Task<DocumentType?> GetDocumentTypeByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            return await _context.DocumentTypes
                .Include(d => d.DocumentTypeMaster)
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.EditedByNavigation)
                .FirstOrDefaultAsync(d => d.DocumentTypeId == id, ct);
        }

       
        public async Task<int> CreateDocumentTypeAsync(
            DocumentType entity,
            CancellationToken ct = default)
        {
            _context.DocumentTypes.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity.DocumentTypeId;
        }

       
        public async Task UpdateDocumentTypeAsync(
            DocumentType entity,
            CancellationToken ct = default)
        {
            _context.DocumentTypes.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

      
        public async Task SoftDeleteDocumentTypeAsync(
            int id,
            int editedBy,
            string reason,
            CancellationToken ct = default)
        {
            var entity = await _context.DocumentTypes
                .FirstOrDefaultAsync(d => d.DocumentTypeId == id, ct)
                ?? throw new KeyNotFoundException($"DocumentType ID {id} not found.");

            var oldSnapshot = new
            {
                entity.DocumentTypeId,
                entity.DocumentTypeName,
                entity.IsActive
            };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            // Add to AuditLog
            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentType),
                entity.DocumentTypeId.ToString(),
                System.Text.Json.JsonSerializer.Serialize(oldSnapshot),
                System.Text.Json.JsonSerializer.Serialize(entity),
                reason ?? "Soft deleted DocumentType",
                editedBy,
                ct);

            entity.ReasonId = auditId;
            _context.DocumentTypes.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<DocumentType?> GetByNameAndMasterAsync(string name, int masterId, CancellationToken ct)
        {
            return await _context.DocumentTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.DocumentTypeMasterId == masterId &&
                    x.DocumentTypeName.ToLower() == name.ToLower(), ct);
        }
    }
}
