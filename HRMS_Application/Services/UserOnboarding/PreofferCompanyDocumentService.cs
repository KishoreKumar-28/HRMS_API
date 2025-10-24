using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Infrastructure.Interfaces.Audit;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserOnboarding
{
    public class PreofferCompanyDocumentService :  IPreofferCompanyDocumentService
    {
        private readonly IPreofferCompanyDocument _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IDocumentType _documentTypeRepo;

        public PreofferCompanyDocumentService(
            IPreofferCompanyDocument repo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser,
            IDocumentType documentTypeRepo)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
            _documentTypeRepo = documentTypeRepo;
        }

        #region Create
        public async Task<bool> CreatePreofferCompanyDocumentAsync(PreofferCompanyDocumentCreateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "PreofferCompanyDocument DTO cannot be null.");

            if (dto.CompanyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.");

            if (dto.DocumentTypeId <= 0)
                throw new ArgumentException("DocumentTypeId is required.");

            dto.CreatedBy = _currentUser.UserIdInt();
            if (dto.CreatedBy <= 0)
                throw new ArgumentException("Invalid CreatedBy user.");

            // Duplicate check (Company + DocumentType)
            bool exists = await _repo.ExistsAsync(dto.CompanyId, dto.DocumentTypeId, ct);
            if (exists)
                throw new InvalidOperationException("This document type is already assigned to the selected company.");

            // Validate DocumentTypeId exists
            var documentType = await _documentTypeRepo.GetDocumentTypeByIdAsync(dto.DocumentTypeId, ct);
            if (documentType == null)
                throw new KeyNotFoundException($"DocumentType ID {dto.DocumentTypeId} not found.");

            var entity = new PreofferCompanyDocument
            {
                CompanyId = dto.CompanyId,
                DocumentTypeId = dto.DocumentTypeId,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var id = await _repo.CreatePreofferCompanyDocumentAsync(entity, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferCompanyDocument),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new Preoffer Company Document",
                dto.CreatedBy,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdatePreofferCompanyDocumentAsync(entity, ct);

            return true;
        }
        #endregion
        /// <summary>
        /// Converts a <see cref="PreofferCompanyDocument"/> entity into a lightweight
        /// object suitable for JSON serialization in the AuditLog.
        /// </summary>
        private static object ToAuditObject(PreofferCompanyDocument entity)
        {
            return new
            {
                entity.PreofferCompanyDocId,
                entity.CompanyId,
                CompanyName = entity.Company?.Name ?? string.Empty,
                entity.DocumentTypeId,
                DocumentTypeName = entity.DocumentType?.DocumentTypeName ?? string.Empty,
                DocumentTypeMasterName = entity.DocumentType?.DocumentTypeMaster?.DocumentTypeMasterName ?? string.Empty,
                entity.IsActive,
                entity.CreatedBy,
                CreatedByName = entity.CreatedByNavigation?.UserName ?? string.Empty,
                entity.CreatedAt,
                entity.EditedBy,
                EditedByName = entity.EditedByNavigation?.UserName ?? string.Empty,
                entity.EditedAt,
                entity.ReasonId
            };
        }

        #region Update
        // PreofferCompanyDocumentService.cs
        public async Task<bool> UpdatePreofferCompanyDocumentAsync(PreofferCompanyDocumentUpdateDto dto, CancellationToken ct)
        {
            // 1) Validate IDs
            if (dto.PreofferCompanyDocId <= 0)
                throw new ArgumentException("PreofferCompanyDocId is required.", nameof(dto.PreofferCompanyDocId));
            if (dto.CompanyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(dto.CompanyId));
            if (dto.DocumentTypeId <= 0)
                throw new ArgumentException("DocumentTypeId is required.", nameof(dto.DocumentTypeId));

            // 2) Who is editing?
            dto.EditedBy = _currentUser.UserIdInt();
            if (dto.EditedBy <= 0)
                throw new ArgumentException("Invalid EditedBy user.");

            // 3) Load existing row
            var entity = await _repo.GetPreofferCompanyDocumentByIdAsync(dto.PreofferCompanyDocId, ct)
                ?? throw new KeyNotFoundException($"PreofferCompanyDocument ID {dto.PreofferCompanyDocId} not found.");

            // Guard against cross-company tampering (optional but recommended)
            if (entity.CompanyId != dto.CompanyId)
                throw new InvalidOperationException("CompanyId mismatch for the requested document.");

            // 4) Validate new DocumentType exists
            var dt = await _documentTypeRepo.GetDocumentTypeByIdAsync(dto.DocumentTypeId, ct)
                ?? throw new KeyNotFoundException($"DocumentType ID {dto.DocumentTypeId} not found.");

            // 5) Duplicate check within same company (exclude current row)
            var duplicateExists = await _repo.ExistsForCompanyExceptIdAsync(dto.CompanyId, dto.DocumentTypeId, dto.PreofferCompanyDocId, ct);
            if (duplicateExists)
                throw new InvalidOperationException("This document type is already assigned to the selected company.");

            // 6) Snapshot for audit
            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(entity));

            // 7) Apply updates
            entity.DocumentTypeId = dto.DocumentTypeId;
            if (dto.IsActive.HasValue)
                entity.IsActive = dto.IsActive.Value;

            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            // 8) Persist
            await _repo.UpdatePreofferCompanyDocumentAsync(entity, ct);

            // 9) Audit
            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferCompanyDocument),
                entity.PreofferCompanyDocId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                string.IsNullOrWhiteSpace(dto.ReasonToEdit) ? "Updated Preoffer Company Document" : dto.ReasonToEdit!,
                dto.EditedBy,
                ct);

            // 10) Back-link audit
            entity.ReasonId = auditId;
            await _repo.UpdatePreofferCompanyDocumentAsync(entity, ct);

            return true;
        }


        #endregion

        #region Deactivate
        public async Task<bool> DeactivatePreofferCompanyDocumentAsync(long id, string reason, CancellationToken ct)
        {
            var userId = _currentUser.UserIdInt();
            if (userId <= 0)
                throw new ArgumentException("Invalid EditedBy user.");

            var existing = await _repo.GetPreofferCompanyDocumentByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PreofferCompanyDocument ID {id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(existing);

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdatePreofferCompanyDocumentAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferCompanyDocument),
                existing.PreofferCompanyDocId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(existing),
                reason ?? "Deactivated Preoffer Company Document",
                userId,
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdatePreofferCompanyDocumentAsync(existing, ct);

            return true;
        }
        #endregion

        #region Get by Company
        public async Task<IEnumerable<PreofferCompanyDocument>> GetPreofferCompanyDocumentsByCompanyIdAsync(Guid companyId, CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.");

            return await _repo.GetPreofferCompanyDocumentsByCompanyIdAsync(companyId, ct);
        }
        #endregion

        #region Get by Company with Master Details
        public async Task<IEnumerable<PreofferCompanyDocumentListDto>> GetPreofferCompanyDocumentsWithMasterAsync(Guid companyId, CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.");

            return await _repo.GetPreofferCompanyDocumentsWithMasterAsync(companyId, ct);
        }
        #endregion
    }
}
