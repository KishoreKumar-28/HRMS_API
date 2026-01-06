using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.KnowledgeBase;
using System.Text.Json;


namespace HRMS_Application.Services.KnowledgeBase
{
    public class KnowledgeBaseDataService : IKnowledgeBaseDataService
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IAuditRepository _auditRepository;
        private readonly IKnowledgeBaseDataRepo _knowledgeBaseDataRepo;
        public KnowledgeBaseDataService(CurrentUserAccessor currentUser, IAuditRepository auditRepository, IKnowledgeBaseDataRepo knowledgeBaseDataRepo)
        {
            _currentUser = currentUser;
            _auditRepository = auditRepository;
            _knowledgeBaseDataRepo = knowledgeBaseDataRepo;
        }

        public async Task<List<KnowledgeBaseDataGridDto>> GetAllKnowledgeBaseDataAsync(Guid companyId, bool? isActive, string? sortOrder, CancellationToken ct)
        {
            return await _knowledgeBaseDataRepo.GetAllKnowledgeBaseDataAsync(companyId, isActive, sortOrder, ct);
        }

        public async Task<bool> CreateKnowledgeBaseDataAsync(KnowledgeBaseDataCreateDto dto, CancellationToken ct)
        {
            ValidateKnowledgeBaseDataDto(dto);
            var existing = await _knowledgeBaseDataRepo.GetByKbConfigId(dto.KBId, ct);

            if (existing != null && existing.IsActive)
                return true; // Already exists, no action needed

            var entity = new KnowledgeBaseDatum
            {
                Kbid = dto.KBId,
                FileName = dto.FileName,
                FileUrl = dto.FileUrl,
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };


            var id = await _knowledgeBaseDataRepo.CreateKnowledgeBaseDataAsync(entity, ct);
            if (id <= 0)
                throw new InvalidOperationException("Failed to create knowledge base data.");

            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new knowledge base data",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = (int?)auditId;
            await _knowledgeBaseDataRepo.UpdateKnowledgeBaseDataAsync(entity, ct);

            return true;
        }



        public async Task<bool> CreateAsync(List<KnowledgeBaseDataCreateDto> dto, CancellationToken ct)
        {
            if (dto == null || dto.Count <= 0)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            var loggedUserCompanyId = _currentUser.CompanyId();
            var companiesKbConfigIds = await _knowledgeBaseDataRepo.GetActiveKbConfigIdsByCompanyIdAsync(loggedUserCompanyId, ct);
            var companyIds = dto.Select(d => d.KBId).Distinct().ToList();
            var invalidKbConfigIds = companyIds.Except(companiesKbConfigIds).ToList();
            if (invalidKbConfigIds.Any())
                throw new ArgumentException("One or more knowledge base config IDs are invalid for the current user's company.", nameof(dto));

            foreach (var item in dto)
            {
                var entity = new KnowledgeBaseDataCreateDto
                {
                    FileName = item.FileName,
                    FileUrl = item.FileUrl,
                    KBId = item.KBId,
                };
                await CreateKnowledgeBaseDataAsync(entity, ct);
            }
            return true;
        }

        public async Task<bool> UpdateKnowledgeBaseDataAsync(KnowledgeBaseDataUpdateDto dto, CancellationToken ct)
        {
            ValidateKnowledgeBaseDataDto(dto);
            var existing = await _knowledgeBaseDataRepo.GetByKbConfigId(dto.KBId, ct);
            if(existing == null || !existing.IsActive)
                throw new InvalidOperationException("Knowledge base data does not exist.");
            var oldSnapshot =existing;
            existing.FileName = dto.FileName;
            existing.FileUrl = dto.FileUrl;
            existing.EditedBy = _currentUser.UserIdInt();
            existing.EditedAt = DateTime.UtcNow;

            await _knowledgeBaseDataRepo.UpdateKnowledgeBaseDataAsync(existing, ct);
         
            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                existing.KbdataId.ToString(),
              JsonSerializer.Serialize(ToAuditObject(oldSnapshot)),
                JsonSerializer.Serialize(ToAuditObject(existing)),
                "Created new knowledge base data",
                _currentUser.UserIdInt(),
                ct);

            existing.ReasonId = (int?)auditId;
            await _knowledgeBaseDataRepo.UpdateKnowledgeBaseDataAsync(existing, ct);

            return true;
        }

        public async Task<bool> UpdateAsync(List<KnowledgeBaseDataUpdateDto> dto, CancellationToken ct)
        {
            if (dto == null || dto.Count <= 0)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            var loggedUserCompanyId = _currentUser.CompanyId();
            var companiesKbConfigIds = await _knowledgeBaseDataRepo.GetActiveKbConfigIdsByCompanyIdAsync(loggedUserCompanyId, ct);
            var companyIds = dto.Select(d => d.KBId).Distinct().ToList();
            var invalidKbConfigIds = companyIds.Except(companiesKbConfigIds).ToList();
            if (invalidKbConfigIds.Any())
                throw new ArgumentException("One or more knowledge base config IDs are invalid for the current user's company.", nameof(dto));

            foreach (var item in dto)
            {
                var entity = new KnowledgeBaseDataUpdateDto
                {
                    FileName = item.FileName,
                    FileUrl = item.FileUrl,
                    KBId = item.KBId,
                };
                await UpdateKnowledgeBaseDataAsync(entity, ct);
            }
            return true;
        }

        private static void ValidateKnowledgeBaseDataDto(KnowledgeBaseDataCreateDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            if (string.IsNullOrEmpty(dto.FileName))
                throw new ArgumentException("FileName is required.", nameof(dto.FileName));
            if (string.IsNullOrEmpty(dto.FileUrl))
                throw new ArgumentException("FileUrl is required.", nameof(dto.FileUrl));
            if (dto.KBId <= 0)
                throw new ArgumentException("Invalid knowledge base master information.", nameof(dto.KBId));
        }
        private static void ValidateKnowledgeBaseDataDto(KnowledgeBaseDataUpdateDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            if (string.IsNullOrEmpty(dto.FileName))
                throw new ArgumentException("FileName is required.", nameof(dto.FileName));
            if (string.IsNullOrEmpty(dto.FileUrl))
                throw new ArgumentException("FileUrl is required.", nameof(dto.FileUrl));
            if (dto.KBId <= 0)
                throw new ArgumentException("Invalid knowledge base master information.", nameof(dto.KBId));
         
        }
        private static KnowledgeBaseDatumAuditDto ToAuditObject(
     KnowledgeBaseDatum? entity)
        {
            if (entity == null)
                return new KnowledgeBaseDatumAuditDto();

            return new KnowledgeBaseDatumAuditDto
            {
                KbdataId = entity.KbdataId,
                Kbid = entity.Kbid,
                FileName = entity.FileName,
                FileUrl = entity.FileUrl,
                IsActive = entity.IsActive,

                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,

                EditedBy = entity.EditedBy,
                EditedAt = entity.EditedAt,

                ReasonId = entity.ReasonId
            };
        }


    }
}
