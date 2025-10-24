using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Application.Services.Masters
{
    public class DocumentTypeServices :  IDocumentTypeServices
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IDocumentType _documentTypeRepo;
        private readonly IAuditRepository _auditRepository;

        public DocumentTypeServices(
            IDocumentType documentTypeRepo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser)
        {
            _documentTypeRepo = documentTypeRepo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
        }

        #region Validation
        private static void ValidateDocumentTypeDto(DocumentTypeCreateDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid document type data.");

            if (string.IsNullOrWhiteSpace(dto.DocumentTypeName))
                throw new ArgumentException("DocumentTypeName is required.", nameof(dto.DocumentTypeName));

            if (dto.DocumentTypeMasterId <= 0)
                throw new ArgumentException("DocumentTypeMasterId is required.", nameof(dto.DocumentTypeMasterId));
        }
        #endregion

        // ===================================================
        // GET (Paged List)
        // ===================================================
        public async Task<PagedResult<DocumentTypeLoadDto>> GetDocumentTypeListPagedAsync(
            string? searchText,
            int? documentTypeMasterId,
            bool? isActive,
            int? pageNo = null,
            int? pageSize = null,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = _documentTypeRepo.GetDocumentTypesQueryable(searchText, documentTypeMasterId, isActive, sortOrder, ct);

            var totalCount = await query.CountAsync(ct);
            List<DocumentType> items;

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                items = await query
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {
                items = await query.ToListAsync(ct);
            }

            var reasonIds = items
                .Where(p => p.ReasonId.HasValue)
                .Select(p => p.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            var result = items.Select(p => new DocumentTypeLoadDto
            {
                DocumentTypeId = p.DocumentTypeId,
                DocumentTypeName = p.DocumentTypeName,
                DocumentTypeMasterId = p.DocumentTypeMasterId,
                DocumentTypeMasterName = p.DocumentTypeMaster?.DocumentTypeMasterName ?? string.Empty,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                EditedAt = p.EditedAt,
                CreatedBy = p.CreatedBy,
                CreatedByName = p.CreatedByNavigation?.UserName ?? string.Empty,
                EditedBy = p.EditedBy,
                EditedByName = p.EditedByNavigation?.UserName ?? string.Empty,
                ReasonId = p.ReasonId,
                Reason = p.ReasonId.HasValue && reasonDict.TryGetValue(p.ReasonId.Value, out var reasonName)
                    ? reasonName ?? string.Empty
                    : string.Empty
            });

            return new PagedResult<DocumentTypeLoadDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<DocumentTypeLoadDto>> GetDocumentTypeListAsync(
    string? searchText,
    int? documentTypeMasterId,
    bool? isActive,
    string? sortOrder = "asc",
    CancellationToken ct = default)
        {
            // 1️⃣ Build base query with filters
            var query = _documentTypeRepo.GetDocumentTypesQueryable(searchText, documentTypeMasterId, isActive, sortOrder, ct);

            // 2️⃣ Fetch all matching records (no pagination)
            var items = await query.ToListAsync(ct);

            // 3️⃣ Collect ReasonIds for audit logs
            var reasonIds = items
                .Where(p => p.ReasonId.HasValue)
                .Select(p => p.ReasonId!.Value)
                .Distinct()
                .ToList();

            // 4️⃣ Load audit logs
            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            // 5️⃣ Project to DTOs
            var result = items.Select(p => new DocumentTypeLoadDto
            {
                DocumentTypeId = p.DocumentTypeId,
                DocumentTypeName = p.DocumentTypeName,
                DocumentTypeMasterId = p.DocumentTypeMasterId,
                DocumentTypeMasterName = p.DocumentTypeMaster?.DocumentTypeMasterName ?? string.Empty,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                EditedAt = p.EditedAt,
                CreatedBy = p.CreatedBy,
                CreatedByName = p.CreatedByNavigation?.UserName ?? string.Empty,
                EditedBy = p.EditedBy,
                EditedByName = p.EditedByNavigation?.UserName ?? string.Empty,
                ReasonId = p.ReasonId,
                Reason = p.ReasonId.HasValue && reasonDict.TryGetValue(p.ReasonId.Value, out var reasonName)
                    ? reasonName ?? string.Empty
                    : string.Empty
            });

            return result;
        }


        // ===================================================
        // CREATE
        // ===================================================
        public async Task<bool> CreateDocumentTypeAsync(DocumentTypeCreateDto dto, CancellationToken ct)
        {
            ValidateDocumentTypeDto(dto);

            dto.CreatedBy = _currentUser.UserIdInt();
            if (dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.");
            var normalizedName = dto.DocumentTypeName?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
                throw new ArgumentException("DocumentTypeName cannot be empty.");
            if (dto.DocumentTypeMasterId <= 0)
                throw new ArgumentException("DocumentTypeMasterId must be valid.");

            var existing = await _documentTypeRepo.GetByNameAndMasterAsync(normalizedName, dto.DocumentTypeMasterId, ct);
            if (existing != null && existing.IsActive)
                throw new InvalidOperationException($"A document type '{normalizedName}' already exists under this master.");


            var entity = new DocumentType
            {
                DocumentTypeName = normalizedName,
                DocumentTypeMasterId = dto.DocumentTypeMasterId,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var id = await _documentTypeRepo.CreateDocumentTypeAsync(entity, ct);
            if (id <= 0)
                throw new InvalidOperationException("Failed to create Document Type.");

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentType),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new Document Type",
                dto.CreatedBy,
                ct);

            entity.ReasonId = auditId;
            await _documentTypeRepo.UpdateDocumentTypeAsync(entity, ct);

            return true;
        }

        // ===================================================
        // UPDATE
        // ===================================================
        public async Task<bool> UpdateDocumentTypeAsync(DocumentTypeUpdateDto dto, CancellationToken ct)
        {
            if (dto.DocumentTypeId <= 0)
                throw new ArgumentException("DocumentTypeId is required.", nameof(dto.DocumentTypeId));

            dto.EditedBy = _currentUser.UserIdInt();
            if (dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

            var entity = await _documentTypeRepo.GetDocumentTypeByIdAsync(dto.DocumentTypeId, ct)
                         ?? throw new KeyNotFoundException($"DocumentType ID {dto.DocumentTypeId} not found.");

            var oldSnapshot = ToAuditObject(entity);

            var normalizedName = dto.DocumentTypeName?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
                throw new ArgumentException("DocumentTypeName cannot be empty.");
            
            if (dto.DocumentTypeMasterId <= 0)
                throw new ArgumentException("DocumentTypeMasterId must be valid.");

            var existing = await _documentTypeRepo.GetByNameAndMasterAsync(normalizedName, dto.DocumentTypeMasterId, ct);
            if (existing != null && existing.DocumentTypeId != dto.DocumentTypeId && existing.IsActive)
                throw new InvalidOperationException(
                    $"Another active Document Type '{normalizedName}' already exists under this master.");

            entity.DocumentTypeName = normalizedName;
            entity.DocumentTypeMasterId = dto.DocumentTypeMasterId;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            if (dto.IsActive.HasValue)
                entity.IsActive = dto.IsActive.Value;

            await _documentTypeRepo.UpdateDocumentTypeAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentType),
                entity.DocumentTypeId.ToString(),
                JsonSerializer.Serialize(oldSnapshot),
                JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit?? "Updated Document Type",
                dto.EditedBy,
                ct);

            entity.ReasonId = auditId;
            await _documentTypeRepo.UpdateDocumentTypeAsync(entity, ct);

            return true;
        }

        // ===================================================
        // DELETE (Soft)
        // ===================================================
        public async Task<bool> DeleteDocumentTypeAsync(int id, int deletedBy, string reasonText, CancellationToken ct)
        {
            if (deletedBy <= 0)
                throw new ArgumentException("DeletedBy is required.");

            var entity = await _documentTypeRepo.GetDocumentTypeByIdAsync(id, ct)
                         ?? throw new KeyNotFoundException($"DocumentType ID {id} not found.");

            var oldSnapshot = ToAuditObject(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _documentTypeRepo.UpdateDocumentTypeAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentType),
                entity.DocumentTypeId.ToString(),
                JsonSerializer.Serialize(oldSnapshot),
                JsonSerializer.Serialize(ToAuditObject(entity)),
                string.IsNullOrWhiteSpace(reasonText)
                    ? "Soft deleted Document Type"
                    : reasonText,
                deletedBy,
                ct);

            entity.ReasonId = auditId;
            await _documentTypeRepo.UpdateDocumentTypeAsync(entity, ct);

            return true;
        }

        // ===================================================
        // TO AUDIT OBJECT
        // ===================================================
        private DocumentTypeCreateDto ToAuditObject(DocumentType entity)
        {
            return new DocumentTypeCreateDto
            {
                DocumentTypeName = entity.DocumentTypeName,
                DocumentTypeMasterId = entity.DocumentTypeMasterId,
                CreatedBy = entity.CreatedBy ?? 0,
                ReasonId = entity.ReasonId
            };
        }
    }
}
