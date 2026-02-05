using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.KnowledgeBase;
using HRMS_Infrastructure.Repository.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.KnowledgeBase
{
    public class KnowledgeBaseMasterService : IKnowledgeBaseMasterService
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IAuditRepository _auditRepository;
        private readonly IKnowledgeBaseRepo _knowledgeBaseRepo;
        public KnowledgeBaseMasterService(CurrentUserAccessor currentUser, IAuditRepository auditRepository,IKnowledgeBaseRepo knowledgeBaseRepo)
        {
            _currentUser = currentUser;
            _auditRepository = auditRepository;
            _knowledgeBaseRepo = knowledgeBaseRepo;
        }
        public async Task<bool> CreateKnowledgeBaseMasterAsync(KnowledgeBaseMasterCreateDto dto,Guid companyId, CancellationToken ct)
        {
            ValidateKnowledgeBaseMasterDto(dto);
            var existing = await _knowledgeBaseRepo
   .GetByNameAsync(dto.ModuleName, companyId, ct);

            if (existing != null && existing.IsActive)
                throw new InvalidOperationException($"A Knowledge Base Master with the name '{dto.ModuleName}' already exists.");

            var entity = new KnowledgeBaseMaster
            {
                CompanyId = companyId,
                ModuleName = dto.ModuleName.Trim(),
                Description = dto.Description?.Trim()??string.Empty,
                ParentId = dto.ParentId,
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
           

            var id = await _knowledgeBaseRepo.CreateKnowledgeBaseMasterAsync(entity, ct);
            if (id <= 0)
                throw new InvalidOperationException("Failed to create knowledge base master.");

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new knowledge base master",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = (int?)auditId;
            await _knowledgeBaseRepo.UpdateKnowledgeBaseMasterAsync(entity, ct);

            return true;
        }

        public async Task<List<KnowledgeBaseMasterGridDto>> GetAllKnowledgeBaseMastersAsync(Guid companyId,string? searchText, int? parentId, bool? isActive, string? sortOrder, CancellationToken ct)
        {
           return await _knowledgeBaseRepo.GetAllKnowledgeBaseMastersAsync(companyId, searchText, parentId, isActive, sortOrder, ct);
        }

        public async Task<KnowledgeBaseMasterDto> GetKnowledgeBaseMasterByIdAsync(int kbId, Guid companyId, CancellationToken ct)
        {
          var entity = await _knowledgeBaseRepo.GetKnowledgeBaseMasterByIdAsync(kbId, ct)
                         ?? throw new KeyNotFoundException($"Knowledge base master ID {kbId} not found.");
            if (entity.CompanyId != companyId)
                throw new UnauthorizedAccessException("You do not have access to view this knowledge base master.");
            return new KnowledgeBaseMasterDto
            {
                KBId = entity.Kbid,
                ModuleName = entity.ModuleName,
                Description = entity.Description,
                ParentId = entity.ParentId,
                ParentModuleName = entity.Parent?.ModuleName ?? "",
                ParentDescription = entity.Parent?.Description,
                CreatedBy= entity.CreatedBy,
                CreatedByName = entity.CreatedByNavigation?.UserName ?? "",
                CreatedAt = entity.CreatedAt,
                EditedBy = entity.EditedBy,
                EditedByName = entity.EditedByNavigation?.UserName ?? "",
                EditedAt = entity.EditedAt,
                IsActive = entity.IsActive
            };
        }

        public async Task<bool> UpdateKnowledgeBaseMasterAsync(KnowledgeBaseMasterUpdateDto dto,Guid companyId, CancellationToken ct)
        {
            if (dto.Kbid <= 0)
                throw new ArgumentException("Knowledge base master id  is required.", nameof(dto.Kbid));

            var entity = await _knowledgeBaseRepo.GetKnowledgeBaseMasterByIdAsync(dto.Kbid, ct)
                         ?? throw new KeyNotFoundException($"Knowledge base master ID {dto.Kbid} not found.");

            if (entity.CompanyId != companyId)
                throw new UnauthorizedAccessException("You do not have access to modify this knowledge base master.");

            var oldSnapshot = ToAuditObject(entity);

            var normalizedName = dto.ModuleName?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
                throw new ArgumentException("Module cannot be empty.");

            var existing = await _knowledgeBaseRepo.GetByNameAsync(normalizedName, companyId,ct);
            if (existing != null && existing.Kbid != dto.Kbid && existing.IsActive)
                throw new InvalidOperationException($"Another active Knowledge base Master with name '{normalizedName}' already exists.");

            entity.ModuleName = normalizedName;
            entity.Description = dto.Description?.Trim();
            entity.EditedBy = _currentUser.UserIdInt();
            entity.EditedAt = DateTime.UtcNow;
            entity.IsActive = true;

            await _knowledgeBaseRepo.UpdateKnowledgeBaseMasterAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                entity.Kbid.ToString(),
                JsonSerializer.Serialize(oldSnapshot),
                JsonSerializer.Serialize(ToAuditObject(entity)),
                dto.ReasonToEdit?? "Updated Knowlege Base Master",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = (int?)auditId;
            await _knowledgeBaseRepo.UpdateKnowledgeBaseMasterAsync(entity, ct);

            return true;
        }

        private static void ValidateKnowledgeBaseMasterDto(KnowledgeBaseMasterCreateDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            if (string.IsNullOrWhiteSpace(dto.ModuleName))
                throw new ArgumentException("ModuleName is required.", nameof(dto.ModuleName));

            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new ArgumentException("Description is required.", nameof(dto.Description));
        }
        private KnowledgeBaseMasterCreateDto ToAuditObject(KnowledgeBaseMaster entity)
        {
            return new KnowledgeBaseMasterCreateDto
            {
                ModuleName = entity.ModuleName,
                Description = entity.Description,
                ParentId = entity.ParentId
            };
        }
    }
}
