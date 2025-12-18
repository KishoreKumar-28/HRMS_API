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

        public async Task<List<KnowledgeBaseConfigGridDto>> GetAllKnowledgeBaseConfigAsync(Guid? companyId,bool? isActive, string? sortOrder, CancellationToken ct)
        {
            return await _knowledgeBaseConfigRepo.GetAllKnowledgeBaseConfigAsync(companyId, isActive, sortOrder, ct);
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

        private static void ValidateKnowledgeBaseConfigDto(KnowledgeConfigInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            if (dto.CompanyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(dto.CompanyId));

            if (dto.KBId<=0)
                throw new ArgumentException("Invalid knowlwdge base master information.", nameof(dto.KBId));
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
