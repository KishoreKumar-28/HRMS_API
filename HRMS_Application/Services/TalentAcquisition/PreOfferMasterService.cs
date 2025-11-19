using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class PreOfferMasterService : IPreOfferMasterService
    {
        private readonly IPreOfferMasterRepo _repo;
        private readonly IAuditRepository _auditRepository;

        public PreOfferMasterService(
            IPreOfferMasterRepo repo,
            IAuditRepository auditRepository
           )
        {
            _repo = repo;
            _auditRepository = auditRepository;
           
        }

        public async Task<PagedResult<PreofferTemplateDto>> GetPreofferTemplatesAsync(
            short? id,
            short? branchId,
            Guid companyId,
            int? pageNo = null,
            int? pageSize = null,
            CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching PreofferTemplates. Id={id}, BranchId={branchId}, CompanyId={companyId}, PageNo={pageNo}, PageSize={pageSize}");

            var templates = (await _repo.GetPreofferTemplatesAsync(id, companyId, branchId, ct)).ToList();

            var dtos = templates.Select(t => new PreofferTemplateDto
            {
                PreofferId = t.PreofferId,
                CompanyId = t.CompanyId,
                BranchId = t.BranchId,
                TemplateUrl = t.TemplateUrl,
                TemplateName = t.TemplateName,
                CreatedBy = t.CreatedBy,
                EditedBy = t.EditedBy,
                CreatedAt = t.CreatedAt,
                EditedAt = t.EditedAt,
                IsActive = t.IsActive
            }).ToList();

            int total = dtos.Count;
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var paged = dtos.Skip((pageNo.Value - 1) * pageSize.Value).Take(pageSize.Value).ToList();
                return new PagedResult<PreofferTemplateDto>
                {
                    Items = paged,
                    TotalCount = total,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<PreofferTemplateDto>
            {
                Items = dtos,
                TotalCount = total,
                PageNo = 0,
                PageSize = 0
            };
        }

        public async Task<PreofferTemplateDto> AddPreofferTemplateAsync(PreofferTemplateRequest request, int userId,  CancellationToken ct = default)
        {
            Guard.NotNull(request, nameof(request));
            Guard.Positive(userId, nameof(userId));
            if (string.IsNullOrWhiteSpace(request.TemplateUrl))
                throw new ValidationException("TemplateUrl must not be empty.");
            if (request.BranchId <= 0)
                throw new ValidationException("Invalid BranchId.");

            AppLogger.Info($"[Service] Creating PreofferTemplate Name='{request.TemplateName}', CompanyId={request.CompanyId}, BranchId={request.BranchId}, By={userId}");

           
            var existing = (await _repo.GetPreofferTemplatesAsync(null, (Guid)request.CompanyId, request.BranchId, ct))
                .FirstOrDefault(p => !string.IsNullOrEmpty(p.TemplateName) &&
                                     p.TemplateName!.Equals(request.TemplateName?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (existing != null)
                throw new InvalidOperationException($"Template '{request.TemplateName}' already exists for this branch.");

            var entity = new PreofferTemplate
            {
                CompanyId = (Guid)request.CompanyId,
                BranchId = request.BranchId,
                TemplateUrl = request.TemplateUrl.Trim(),
                TemplateName = request.TemplateName?.Trim(),
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            entity = await _repo.AddAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferTemplate),
                entity.PreofferId.ToString(),
                null,
                entity,
                "PreofferTemplate Created",
                userId,
                ct);


            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] PreofferTemplate created successfully. Id={entity.PreofferId}, CompanyId={(Guid)request.CompanyId}");

            return new PreofferTemplateDto
            {
                PreofferId = entity.PreofferId,
                CompanyId = entity.CompanyId,
                BranchId = entity.BranchId,
                TemplateUrl = entity.TemplateUrl,
                TemplateName = entity.TemplateName,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                IsActive = entity.IsActive
            };
        }

        public async Task<bool> UpdatePreofferTemplateAsync(short id, PreofferTemplateRequest request, int userId,  CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(request, nameof(request));
            Guard.Positive(userId, nameof(userId));

            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity == null)
                throw new KeyNotFoundException($"PreofferTemplate with Id {id} not found.");

           

            var oldSnapshot = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });

            entity.BranchId = request.BranchId > 0 ? request.BranchId : entity.BranchId;
            entity.TemplateUrl = string.IsNullOrWhiteSpace(request.TemplateUrl) ? entity.TemplateUrl : request.TemplateUrl.Trim();
            entity.TemplateName = string.IsNullOrWhiteSpace(request.TemplateName) ? entity.TemplateName : request.TemplateName.Trim();
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferTemplate),
                entity.PreofferId.ToString(),
                oldSnapshot,
                newSnapshot,
            request.reasonToEdit ?? "Employee Family Details Updated",
                userId,
                ct);

           
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] PreofferTemplate updated successfully. Id={id}");
            return true;
        }

        public async Task<bool> DeletePreofferTemplateAsync(short id, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(userId, nameof(userId));

            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity == null)
            {
                AppLogger.Warn($"[Service] PreofferTemplate not found for deletion. Id={id}");
                return false;
            }

            // If you need to ensure template not referenced anywhere else, check here

            var oldSnapshot = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity, new JsonSerializerOptions { WriteIndented = true });

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferTemplate),
                entity.PreofferId.ToString(),
                oldSnapshot,
                newSnapshot,
                "PreofferTemplate marked as inactive",
                userId,
                ct);

           
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"[Service] PreofferTemplate soft deleted. Id={id}");
            return true;
        }

    }

}
