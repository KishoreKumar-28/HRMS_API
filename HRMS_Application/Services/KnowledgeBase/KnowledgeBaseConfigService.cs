using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.KnowledgeBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.KnowledgeBase
{
    public class KnowledgeBaseConfigService:IKnowledgeBaseConfigService
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IAuditRepository _auditRepository;
        private readonly IKnowledgeBaseConfigRepo _knowledgeBaseConfigRepo;
        public KnowledgeBaseConfigService(CurrentUserAccessor currentUser, IAuditRepository auditRepository, IKnowledgeBaseConfigRepo knowledgeBasConfigRepo)
        {
            _currentUser = currentUser;
            _auditRepository = auditRepository;
            _knowledgeBaseConfigRepo = knowledgeBasConfigRepo;
        }

        public async Task<List<KnowledgeBaseConfigGridDto>> GetAllKnowledgeBaseConfigAsync(Guid? companyId, bool? isActive, string? sortOrder, CancellationToken ct)
        {
            return await _knowledgeBaseConfigRepo.GetAllKnowledgeBaseConfigAsync(companyId, isActive, sortOrder, ct);
        }
        public async Task<bool> CreateKnowledgeBaseConfigAsync(KnowledgeConfigInDto dto, CancellationToken ct)
        {
            ValidateKnowledgeBaseConfigDto(dto);
            var existing = await _knowledgeBaseConfigRepo.GetByCompanyKbId(dto.CompanyId,dto.KBId, ct);

            if (existing != null && existing.IsActive)
                return true; // Already exists, no action needed

            var entity = new KnowledgeBaseConfig
            {
                CompanyId = dto.CompanyId,
                Kbid = dto.KBId,
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };


            var id = await _knowledgeBaseConfigRepo.CreateKnowledgeBaseConfigAsync(entity, ct);
            if (id <= 0)
                throw new InvalidOperationException("Failed to create knowledge base configuration.");

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new knowledge base configuration",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = (int?)auditId;
            await _knowledgeBaseConfigRepo.UpdateKnowledgeBaseConfigAsync(entity, ct);

            return true;
        }

      

        public async Task<bool> CreateAsync(KnowledgeConfigCreateDto dto, CancellationToken ct)
        {
            if(dto==null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");
            foreach(var item in dto.KBIds)
            {
                var entity = new KnowledgeConfigInDto
                {
                    CompanyId = dto.CompanyId,
                    KBId = item
                };
                await CreateKnowledgeBaseConfigAsync(entity, ct);
            }
            return true;
        }

        public async Task<bool> UpdateKnowledgeBaseConfigAsync(KnowledgeConfigUpdateInDto dto, CancellationToken ct)
        {
            ValidateKnowledgeBaseConfigDto(dto);

            var checkNew = await _knowledgeBaseConfigRepo.GetByCompanyKbIdExists(dto.CompanyId, dto.KBId, ct);
            if (!checkNew)
            {
                var createDto = new KnowledgeConfigInDto
                {
                    CompanyId = dto.CompanyId,
                    KBId = dto.KBId
                };
                await CreateKnowledgeBaseConfigAsync(createDto, ct);
            }

            var existing = await _knowledgeBaseConfigRepo.GetByCompanyKbId(dto.CompanyId, dto.KBId, ct);

            if (existing != null && existing.IsActive)
                return true; // Already exists, no action needed

            var existingInActive = await _knowledgeBaseConfigRepo.GetByCompanyKbIdInActive(dto.CompanyId, dto.KBId, ct);
            if (existingInActive != null)
            {
                var entity = new KnowledgeBaseConfig
                {
                    KbconfigId = existingInActive != null ? existingInActive.KbconfigId : 0,
                    CompanyId = dto.CompanyId,
                    Kbid = dto.KBId,
                    EditedBy = _currentUser.UserIdInt(),
                    EditedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var Id = existingInActive != null ? existingInActive.KbconfigId : 0;
                await _knowledgeBaseConfigRepo.UpdateKnowledgeBaseConfigAsync(entity, ct);

                var auditId = await _auditRepository.AddAsync(
                    nameof(DocumentTypeMaster),
                    Id.ToString(),
                    JsonSerializer.Serialize(existingInActive != null ? ToAuditObject(existingInActive) : null),
                    JsonSerializer.Serialize(ToAuditObject(entity)),
                    dto.ReasonToEdit,
                    _currentUser.UserIdInt(),
                    ct);

                entity.ReasonId = (int?)auditId;
                await _knowledgeBaseConfigRepo.UpdateKnowledgeBaseConfigAsync(entity, ct);
            }

            return true;
        }

        public async Task<bool> UpdateAsync(KnowledgeConfigUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            List<int> existingIds= await _knowledgeBaseConfigRepo.GetActiveKbIdsByCompanyIdAsync(dto.CompanyId, ct);
            var idsToDelete = existingIds.Except(dto.KBIds).ToList();
            
            foreach (var id in idsToDelete)
            {
                var deleteDto = new KnowledgeConfigUpdateInDto
                {
                    CompanyId = dto.CompanyId,
                    KBId = id,
                    ReasonToEdit = dto.ReasonToEdit
                };
                await DeleteKnowledgeBaseConfigAsync(deleteDto, ct);
            }

            foreach (var item in dto.KBIds)
            {
                var entity = new KnowledgeConfigUpdateInDto
                {
                    CompanyId = dto.CompanyId,
                    KBId = item,
                    ReasonToEdit = dto.ReasonToEdit
                };
                await UpdateKnowledgeBaseConfigAsync(entity, ct);
            }
            return true;
        }


        public async Task<bool> DeleteKnowledgeBaseConfigAsync(KnowledgeConfigUpdateInDto dto, CancellationToken ct)
        {
            ValidateKnowledgeBaseConfigDto(dto);

           var existing = await _knowledgeBaseConfigRepo.GetByCompanyKbIdInActive(dto.CompanyId, dto.KBId, ct);

            if (existing != null && existing.IsActive)
                return true; // Already exists, no action needed

            var existingInActive = await _knowledgeBaseConfigRepo.GetByCompanyKbId(dto.CompanyId, dto.KBId, ct);

            var entity = new KnowledgeBaseConfig
            {
                KbconfigId = existingInActive != null ? existingInActive.KbconfigId : 0,
                CompanyId = dto.CompanyId,
                Kbid = dto.KBId,
                EditedBy = _currentUser.UserIdInt(),
                EditedAt = DateTime.UtcNow,
                IsActive = false
            };

            var Id = existingInActive != null ? existingInActive.KbconfigId : 0;
            await _knowledgeBaseConfigRepo.UpdateKnowledgeBaseConfigAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                Id.ToString(),
                existingInActive != null ? JsonSerializer.Serialize(ToAuditObject(existingInActive)) : null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit,
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = (int?)auditId;
            await _knowledgeBaseConfigRepo.UpdateKnowledgeBaseConfigAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteAsync(KnowledgeConfigUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");
            foreach (var item in dto.KBIds)
            {
                var entity = new KnowledgeConfigUpdateInDto
                {
                    CompanyId = dto.CompanyId,
                    KBId = item,
                    ReasonToEdit = dto.ReasonToEdit
                };
                await DeleteKnowledgeBaseConfigAsync(entity, ct);
            }
            return true;
        }

        private static void ValidateKnowledgeBaseConfigDto(KnowledgeConfigInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            if (dto.CompanyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(dto.CompanyId));

            if (dto.KBId<=0)
                throw new ArgumentException("Invalid knowledge base master information.", nameof(dto.KBId));
        }
        private static void ValidateKnowledgeBaseConfigDto(KnowledgeConfigUpdateInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            if (dto.CompanyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(dto.CompanyId));

            if (dto.KBId <= 0)
                throw new ArgumentException("Invalid knowledge base master information.", nameof(dto.KBId));
        }
        private KnowledgeConfigInDto ToAuditObject(KnowledgeBaseConfig entity)
        {
            return new KnowledgeConfigInDto
            {
                CompanyId = entity.CompanyId,
                KBId = entity.Kbid
            };
        }
    }
}
