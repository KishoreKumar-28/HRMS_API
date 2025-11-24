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
    public class DocumentTypeMasterServices : IDocumentTypeMasterServices
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IDocumentTypeMaster _documentTypeMasterRepo;
        private readonly IAuditRepository _auditRepository;
        private readonly IDocumentType _documentType;
        public DocumentTypeMasterServices(
            IDocumentTypeMaster documentTypeMasterRepo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser,
            IDocumentType documentType)
        {
            _documentTypeMasterRepo = documentTypeMasterRepo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
            _documentType = documentType;
        }

        #region Validation
        private static void ValidateDocumentTypeMasterDto(DocumentTypeMasterCreateDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid document type master data.");

            if (string.IsNullOrWhiteSpace(dto.DocumentTypeMasterName))
                throw new ArgumentException("DocumentTypeMasterName is required.", nameof(dto.DocumentTypeMasterName));

            if (string.IsNullOrWhiteSpace(dto.Type))
                throw new ArgumentException("Type is required.", nameof(dto.Type));
        }
        #endregion

        public async Task<PagedResult<DocumentTypeMasterLoadDto>> GetDocumentTypeMasterListPagedAsync(
            string? searchText,
            string? type,
            bool? isActive,
            int? pageNo = null,
            int? pageSize = null,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var query = _documentTypeMasterRepo.GetDocumentTypeMastersQueryable(searchText, type, isActive, sortOrder, ct);

            var totalCount = await query.CountAsync(ct);
            List<DocumentTypeMaster> items;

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

            var result = items.Select(p => new DocumentTypeMasterLoadDto
            {
                DocumentTypeMasterId = p.DocumentTypeMasterId,
                DocumentTypeMasterName = p.DocumentTypeMasterName,
                Type = p.Type,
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

            return new PagedResult<DocumentTypeMasterLoadDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        // ===================================================
        // CREATE
        // ===================================================
        public async Task<bool> CreateDocumentTypeMasterAsync(DocumentTypeMasterCreateDto dto, CancellationToken ct)
        {
            ValidateDocumentTypeMasterDto(dto);


            var normalizedName = dto.DocumentTypeMasterName?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
                throw new ArgumentException("DocumentTypeMasterName cannot be empty.");
     
            var existing = await _documentTypeMasterRepo
    .GetByNameAsync(normalizedName, ct);

            if (existing != null && existing.IsActive)
                throw new InvalidOperationException($"A Document Type Master with the name '{normalizedName}' already exists.");

            var entity = new DocumentTypeMaster
            {
                DocumentTypeMasterName = normalizedName,
                Type= dto.Type?.Trim(),
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var id = await _documentTypeMasterRepo.CreateDocumentTypeMasterAsync(entity, ct);
            if (id <= 0)
                throw new InvalidOperationException("Failed to create Document Type Master.");

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new Document Type Master",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = auditId;
            await _documentTypeMasterRepo.UpdateDocumentTypeMasterAsync(entity, ct);

            return true;
        }

        // ===================================================
        // UPDATE
        // ===================================================
        public async Task<bool> UpdateDocumentTypeMasterAsync(DocumentTypeMasterUpdateDto dto, CancellationToken ct)
        {
            if (dto.DocumentTypeMasterId <= 0)
                throw new ArgumentException("DocumentTypeMasterId is required.", nameof(dto.DocumentTypeMasterId));

            var entity = await _documentTypeMasterRepo.GetDocumentTypeMasterByIdAsync(dto.DocumentTypeMasterId, ct)
                         ?? throw new KeyNotFoundException($"DocumentTypeMaster ID {dto.DocumentTypeMasterId} not found.");

            var oldSnapshot = ToAuditObject(entity);

            var normalizedName = dto.DocumentTypeMasterName?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
                throw new ArgumentException("DocumentTypeMasterName cannot be empty.");

            var existing = await _documentTypeMasterRepo.GetByNameAsync(normalizedName, ct);
            if (existing != null && existing.DocumentTypeMasterId != dto.DocumentTypeMasterId && existing.IsActive)
                throw new InvalidOperationException($"Another active Document Type Master with name '{normalizedName}' already exists.");

            entity.DocumentTypeMasterName = normalizedName;
            entity.Type = dto.Type?.Trim();
            entity.EditedBy = _currentUser.UserIdInt();
            entity.EditedAt = DateTime.UtcNow;
            entity.IsActive = true;

            await _documentTypeMasterRepo.UpdateDocumentTypeMasterAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                entity.DocumentTypeMasterId.ToString(),
                JsonSerializer.Serialize(oldSnapshot),
                JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit ?? "Updated Document Type Master",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = auditId;
            await _documentTypeMasterRepo.UpdateDocumentTypeMasterAsync(entity, ct);

            return true;
        }

        // ===================================================
        // DELETE (Soft)
        // ===================================================
        public async Task<bool> DeleteDocumentTypeMasterAsync(int id, int deletedBy, string reasonText, CancellationToken ct)
        {
            if (deletedBy <= 0)
                throw new ArgumentException("DeletedBy is required.");

            var entity = await _documentTypeMasterRepo.GetDocumentTypeMasterByIdAsync(id, ct)
                         ?? throw new KeyNotFoundException($"DocumentTypeMaster ID {id} not found.");

            var oldSnapshot = ToAuditObject(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _documentTypeMasterRepo.UpdateDocumentTypeMasterAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                entity.DocumentTypeMasterId.ToString(),
                JsonSerializer.Serialize(oldSnapshot),
                JsonSerializer.Serialize(ToAuditObject(entity)),
                string.IsNullOrWhiteSpace(reasonText)
                    ? "Soft deleted Document Type Master"
                    : reasonText,
                deletedBy,
                ct);

            entity.ReasonId = auditId;
            await _documentTypeMasterRepo.UpdateDocumentTypeMasterAsync(entity, ct);

            return true;
        }

        // ===================================================
        // TO AUDIT OBJECT
        // ===================================================
        private DocumentTypeMasterCreateDto ToAuditObject(DocumentTypeMaster entity)
        {
            return new DocumentTypeMasterCreateDto
            {
                DocumentTypeMasterName = entity.DocumentTypeMasterName,
                Type=entity.Type
            };
        }


        public async Task<IEnumerable<DocumentTypeMasterLoadDto>> GetDocumentTypeMasterListAsync(
    string? searchText,
    string? type,
    bool? isActive,
    string? sortOrder = "asc",
    CancellationToken ct = default)
        {
            // 1️⃣ Base query with filters
            var query = _documentTypeMasterRepo.GetDocumentTypeMastersQueryable(searchText,type, isActive, sortOrder, ct);

            // 2️⃣ Retrieve all items
            var items = await query.ToListAsync(ct);

            // 3️⃣ Collect ReasonIds for audit logs
            var reasonIds = items
                .Where(p => p.ReasonId.HasValue)
                .Select(p => p.ReasonId!.Value)
                .Distinct()
                .ToList();

            // 4️⃣ Load audit logs if any
            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            // 5️⃣ Project results into DTOs
            var result = items.Select(p => new DocumentTypeMasterLoadDto
            {
                DocumentTypeMasterId = p.DocumentTypeMasterId,
                DocumentTypeMasterName = p.DocumentTypeMasterName,
                Type = p.Type,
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

        public async Task<List<DocumentTypeMasterGetDto>> GetDocumentTypeMasterListAllAsync(int? id = null,string? type=null, CancellationToken ct = default)
        {
            List<DocumentTypeMasterGetDto> documentTypeMasterGetDtos = new List<DocumentTypeMasterGetDto>();
            var docMasterIds = _documentTypeMasterRepo.GetDocumentTypeMastersIdQueryable(id, type, ct);
            var items = await docMasterIds.ToListAsync(ct);
            if (items == null || items.Count == 0)
            {
                return new List<DocumentTypeMasterGetDto>();
            }
            foreach (var item in items)
            {
                DocumentTypeMasterGetDto documentTypeMasterGetDto = new DocumentTypeMasterGetDto
                {
                    DocumentTypeMasterId = item.DocumentTypeMasterId,
                    DocumentTypeMasterName = item.DocumentTypeMasterName,
                    Type= item.Type,
                    DocumentTypes = new List<DocumentTypeGetDto>()
                };
                var docItems = await _documentType.GetAllDocumentTypesAsync(item.DocumentTypeMasterId, type, true, "asc", ct);
                documentTypeMasterGetDto.DocumentTypes = docItems
    .Select(d => new DocumentTypeGetDto
    {
        DocumentTypeId = d.DocumentTypeId,
        DocumentTypeName = d.DocumentTypeName,
        CreatedAt=d.CreatedAt
    })
    .ToList();
                documentTypeMasterGetDtos.Add(documentTypeMasterGetDto);
            }
            return documentTypeMasterGetDtos;
        }
    }
}