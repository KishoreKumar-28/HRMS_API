using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Infrastructure.Repository.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace HRMS_Application.Services.UserOnboarding
{
    public class PreofferCompanyDocumentService :  IPreofferCompanyDocumentService
    {
        private readonly IDocumentTypeMaster _documentTypeMasterRepo;
        private readonly IPreofferCompanyDocument _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IDocumentType _documentTypeRepo;

        public PreofferCompanyDocumentService(
            IPreofferCompanyDocument repo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser,
            IDocumentType documentTypeRepo,
            IDocumentTypeMaster documentTypeMasterRepo)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
            _documentTypeRepo = documentTypeRepo;
            _documentTypeMasterRepo = documentTypeMasterRepo;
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
                IsRequired = dto.IsRequired,
                CreatedBy = _currentUser.UserIdInt(),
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
                _currentUser.UserIdInt(),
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
                entity.IsRequired,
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

            if (dto.CompanyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(dto.CompanyId));
            if (dto.DocumentTypeId <= 0)
                throw new ArgumentException("DocumentTypeId is required.", nameof(dto.DocumentTypeId));

            // 3) Load existing row
            var entity = await _repo.GetPreofferCompanyDocumentByDocIdAsync(dto.DocumentTypeId, dto.CompanyId , ct)
                ?? throw new KeyNotFoundException($"DocumentTypeId ID {dto.DocumentTypeId} not found.");

            // Guard against cross-company tampering (optional but recommended)
            if (entity.CompanyId != dto.CompanyId)
                throw new InvalidOperationException("CompanyId mismatch for the requested document.");

            // 4) Validate new DocumentType exists
            var dt = await _documentTypeRepo.GetDocumentTypeByIdAsync(dto.DocumentTypeId, ct)
                ?? throw new KeyNotFoundException($"DocumentType ID {dto.DocumentTypeId} not found.");

            //// 5) Duplicate check within same company (exclude current row)
            //var duplicateExists = await _repo.ExistsForCompanyExceptIdAsync(dto.CompanyId, dto.DocumentTypeId, dto.PreofferCompanyDocId, ct);
            //if (duplicateExists)
            //    throw new InvalidOperationException("This document type is already assigned to the selected company.");

            // 6) Snapshot for audit
            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(entity));

            // 7) Apply updates
            entity.DocumentTypeId = dto.DocumentTypeId;
            entity.IsRequired = dto.IsRequired;
            entity.IsActive = true; // Reactivate if it was inactive
            entity.EditedBy = _currentUser.UserIdInt();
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
                _currentUser.UserIdInt(),
                ct);

            // 10) Back-link audit
            entity.ReasonId = auditId;
            await _repo.UpdatePreofferCompanyDocumentAsync(entity, ct);

            return true;
        }

        public async Task<bool> UpdatePreofferCompanyDocument(PreofferUpdateInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.CompanyId == Guid.Empty) throw new ArgumentException("CompanyId is required", nameof(dto.CompanyId));

            // Safely build list of incoming document type ids and a lookup for IsRequired
            var incomingDocDtos = dto.DocumentTypeIds ?? new List<DocumentTypeReqIdDto>();
            var incomingDocTypeIds = incomingDocDtos
                .Select(d => d.DocumentTypeId)
                .Distinct()
                .ToList();

            var docReqLookup = incomingDocDtos
                .GroupBy(d => d.DocumentTypeId)
                .ToDictionary(g => g.Key, g => g.First().IsRequired);

            var now = DateTime.UtcNow;
            var userId = _currentUser.UserIdInt();

            // Load existing records for the company (pass cancellation token)
            var existingDocs = await _repo.GetPreofferCompanyDocumentsByCompanyIdAsync(dto.CompanyId, ct);
            var existingByDocType = existingDocs.ToDictionary(d => d.DocumentTypeId, d => d);

            // 1) Deactivate any existing document types that are NOT present in incoming list
            foreach (var existing in existingDocs)
            {
                ct.ThrowIfCancellationRequested();

                if (!incomingDocTypeIds.Contains(existing.DocumentTypeId))
                {
                    if (existing.IsActive)
                    {
                        var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(existing));

                        var updatedCopy = new
                        {
                            existing.PreofferCompanyDocId,
                            existing.CompanyId,
                            existing.DocumentTypeId,
                            IsActive = false,
                            EditedBy = userId,
                            EditedAt = now
                        };

                        var newSnapshot = JsonSerializer.Serialize(updatedCopy);

                        string reason = string.IsNullOrWhiteSpace(dto.ReasonToEdit)
                            ? "Deactivated Preoffer Company Document"
                            : dto.ReasonToEdit!;

                        var auditId = await _auditRepository.AddAsync(
                            nameof(PreofferCompanyDocument),
                            existing.PreofferCompanyDocId.ToString(),
                            oldSnapshot,
                            newSnapshot,
                            reason,
                            userId,
                            ct);

                        existing.ReasonId = auditId;
                        existing.IsActive = false;
                        existing.EditedBy = userId;
                        existing.EditedAt = now;
                        await _repo.UpdatePreofferCompanyDocumentAsync(existing, ct);
                    }
                }
            }

            // Refresh existing list to include any changes
            var existingAll = await _repo.GetPreofferCompanyDocumentsByCompanyIdAsync(dto.CompanyId, ct);
            var existingAllByDocType = existingAll.ToDictionary(d => d.DocumentTypeId, d => d);

            // 2) For each incoming docType: reactivate/update or create new
            foreach (var docTypeId in incomingDocTypeIds)
            {
                ct.ThrowIfCancellationRequested();

                // Determine IsRequired for this docType (default false if not present)
                bool isRequired = docReqLookup.TryGetValue(docTypeId, out var req) && req;

                if (existingAllByDocType.TryGetValue(docTypeId, out var existing))
                {
                    // Exists: if inactive -> re-activate; if active -> update IsRequired/EditedBy/EditedAt
                    if (!existing.IsActive)
                    {
                        var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(existing));

                        var updatedCopy = new
                        {
                            existing.PreofferCompanyDocId,
                            existing.CompanyId,
                            existing.DocumentTypeId,
                            IsActive = true,
                            IsRequired = isRequired,
                            EditedBy = userId,
                            EditedAt = now
                        };

                        var newSnapshot = JsonSerializer.Serialize(updatedCopy);

                        string reason = string.IsNullOrWhiteSpace(dto.ReasonToEdit)
                            ? "Re-activated Preoffer Company Document"
                            : dto.ReasonToEdit!;

                        var auditId = await _auditRepository.AddAsync(
                            nameof(PreofferCompanyDocument),
                            existing.PreofferCompanyDocId.ToString(),
                            oldSnapshot,
                            newSnapshot,
                            reason,
                            userId,
                            ct);

                        existing.ReasonId = auditId;
                        existing.IsActive = true;
                        existing.IsRequired = isRequired;
                        existing.EditedBy = userId;
                        existing.EditedAt = now;
                        await _repo.UpdatePreofferCompanyDocumentAsync(existing, ct);
                    }
                    else
                    {
                        // Already active -> update IsRequired and audit the change
                        var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(existing));

                        existing.IsRequired = isRequired;
                        existing.EditedBy = userId;
                        existing.EditedAt = now;
                        await _repo.UpdatePreofferCompanyDocumentAsync(existing, ct);

                        string reason = string.IsNullOrWhiteSpace(dto.ReasonToEdit)
                            ? "Updated Preoffer Company Document"
                            : dto.ReasonToEdit!;

                        var auditId = await _auditRepository.AddAsync(
                            nameof(PreofferCompanyDocument),
                            existing.PreofferCompanyDocId.ToString(),
                            oldSnapshot,
                            JsonSerializer.Serialize(ToAuditObject(existing)),
                            reason,
                            userId,
                            ct);

                        existing.ReasonId = auditId;
                        await _repo.UpdatePreofferCompanyDocumentAsync(existing, ct);
                    }
                }
                else
                {
                    // Not exists: create new active record and audit its creation
                    var newEntity = new PreofferCompanyDocument
                    {
                        CompanyId = dto.CompanyId,
                        DocumentTypeId = docTypeId,
                        IsRequired = isRequired,
                        CreatedBy = _currentUser.UserIdInt(),
                        CreatedAt = now,
                        IsActive = true
                    };

                    string reason = string.IsNullOrWhiteSpace(dto.ReasonToEdit)
                        ? "Created Preoffer Company Document"
                        : dto.ReasonToEdit!;

                    var id = await _repo.CreatePreofferCompanyDocumentAsync(newEntity, ct);

                    if (id <= 0)
                        throw new InvalidOperationException("Failed to create PreofferCompanyDocument.");

                    // Set returned id on entity (so later updates have correct PK)
                    newEntity.PreofferCompanyDocId = id;

                    var auditId = await _auditRepository.AddAsync(
                        nameof(PreofferCompanyDocument),
                        id.ToString(),
                        null,
                        JsonSerializer.Serialize(ToAuditObject(newEntity)),
                        reason,
                        _currentUser.UserIdInt(),
                        ct);

                    newEntity.ReasonId = auditId;
                    await _repo.UpdatePreofferCompanyDocumentAsync(newEntity, ct);
                }
            }

            return true;
        }


        //public async Task<bool> UpdatePreofferCompanyDocument(PreofferUpdateInDto dto, CancellationToken ct = default)
        //{
        //    if (dto == null) throw new ArgumentNullException(nameof(dto));
        //    if (dto.CompanyId == Guid.Empty) throw new ArgumentException("CompanyId is required", nameof(dto.CompanyId));

        //    foreach (var docId in dto.DocumentTypeIds)
        //    {
        //        PreofferCompanyDocumentUpdateDto newDto = new PreofferCompanyDocumentUpdateDto();
        //        newDto.CompanyId = dto.CompanyId;
        //        newDto.DocumentTypeId = docId.DocumentTypeId;
        //        newDto.IsRequired = docId.IsRequired;
        //        newDto.ReasonToEdit = dto.ReasonToEdit;
        //        var result = await UpdatePreofferCompanyDocumentAsync(newDto, ct);
        //    }

        //    return true;
        //}


        #endregion

        #region Deactivate
        public async Task<bool> DeactivatePreofferCompanyDocumentAsync(long id, string reason, CancellationToken ct)
        {
            var userId = _currentUser.UserIdInt();
            if (userId <= 0)
                throw new ArgumentException("Invalid EditedBy user.");

            var existing = await _repo.GetPreofferCompanyDocumentByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PreofferCompanyDocument ID {id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(existing));

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdatePreofferCompanyDocumentAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferCompanyDocument),
                existing.PreofferCompanyDocId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditObject(existing)),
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
        public async Task<IEnumerable<PreofferCompanyDocGetDto>> GetPreofferCompanyDocumentsWithMasterAsync(Guid companyId,string? type, CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.");
            List<PreofferCompanyDocGetDto> preofferCompanyDocGetDtos = new List<PreofferCompanyDocGetDto>();
            var docMasterIds = _documentTypeMasterRepo.GetDocumentTypeMastersIdQueryable(null, type, ct);
            var items = await docMasterIds.ToListAsync(ct);
            if (items == null || items.Count == 0)
            {
                return new List<PreofferCompanyDocGetDto>();
            }
            foreach (var item in items)
            {
                PreofferCompanyDocGetDto documentTypeMasterGetDto = new PreofferCompanyDocGetDto
                {
                    DocumentTypeMasterId = item.DocumentTypeMasterId,
                    DocumentTypeMasterName = item.DocumentTypeMasterName,
                    DocumentTypes = new List<PreofferCompanyDocTypeGetDto>()
                };
                var docItems = _repo.QueryPreofferCompanyDocumentsWithMaster(companyId, item.DocumentTypeMasterId);
                documentTypeMasterGetDto.DocumentTypes = docItems.Select(d => new PreofferCompanyDocTypeGetDto
    {
        PreofferCompanyDocId = d.PreofferCompanyDocId,
                    DocumentTypeId = d.DocumentTypeId,
        DocumentTypeName = d.DocumentTypeName,
        IsRequired = d.IsRequired,
                    CreatedAt = d.CreatedAt
    })
    .ToList();
                preofferCompanyDocGetDtos.Add(documentTypeMasterGetDto);
            }
          return preofferCompanyDocGetDtos;
        }

        /// <summary>
        /// Retrieves a single Pre-offer Company Document record by its unique ID.
        /// </summary>
        /// <param name="id">The unique identifier of the Pre-offer Company Document.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// Returns the Pre-offer Company Document entity if found; otherwise throws a KeyNotFoundException.
        /// </returns>
        public async Task<PreofferCompanyDocument> GetPreofferCompanyDocumentByIdAsync(long id, CancellationToken ct)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid PreofferCompanyDocId.", nameof(id));

            var entity = await _repo.GetPreofferCompanyDocumentByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"Pre-offer Company Document with ID {id} not found.");

            return entity;
        }

        #endregion
    }
}
