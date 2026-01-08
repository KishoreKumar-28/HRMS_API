using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using HRMS_Application.Interfaces.Template;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Template;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Template;
using HRMS_Infrastructure.Interfaces.TemplateType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Template
{
    /// <inheritdoc cref="ITemplateService"/>
    public sealed class TemplateService : ITemplateService
    {
        private readonly ITemplateRepository _repo;
        private readonly ITemplateTypeRepository _typeRepo;

        /// <inheritdoc />
        public TemplateService(ITemplateRepository repo, ITemplateTypeRepository typeRepo)
        {
            _repo = repo;
            _typeRepo = typeRepo;
        }

        /// <inheritdoc />
        public async Task<PagedResult<TemplateOutDto>> PagedListAsync(
            int? templateTypeId,
            bool? isActive,
            string? q,
            int page,
            int pageSize,
            bool isSuperAdmin,
            Guid userCompanyId,
            short? userBranchId,
            CancellationToken ct)
        {
            AppLogger.Info($"TemplateService.PagedListAsync called | templateTypeId={templateTypeId}, isActive={isActive}, q={q}, page={page}, pageSize={pageSize}, isSuperAdmin={isSuperAdmin}, userCompanyId={userCompanyId}, userBranchId={userBranchId}");
            try
            {
                var result = await _repo.PagedListAsync(
                    templateTypeId,
                    isActive,
                    q,
                    userCompanyId,
                    userBranchId,
                    page,
                    pageSize,
                    ct
                );

                return new PagedResult<TemplateOutDto>(
                    result.Page,
                    result.PageSize,
                    result.TotalCount,
                    result.Items.Select(e =>
                        new TemplateOutDto(
                            e.TemplateId,
                            e.Name,
                            e.TemplateTypeId,
                            e.TemplateType.Name,
                            e.TemplateUrl,
                            e.CompanyId,
                            e.BranchId,
                            e.IsActive,
                            e.CreatedByNavigation.UserName,
                            e.CreatedAt,
                            e.UpdatedByNavigation?.UserName ?? null,
                            e.UpdatedAt ?? null
                        )).ToList()
                );
            }
            catch (Exception ex)
            {
                AppLogger.Error("Error in TemplateService.PagedListAsync", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateService.GetAsync called | id={id}");
            try
            {
                Guard.Positive(id, nameof(id));
                var e = await _repo.GetAsync(id, ct);
                return e is null ? null : new TemplateOutDto(e.TemplateId, e.Name, e.TemplateTypeId, e.TemplateType?.Name ?? "", e.TemplateUrl, e.CompanyId, e.BranchId, e.IsActive, e.CreatedByNavigation?.UserName ?? "", e.CreatedAt, e.UpdatedByNavigation?.UserName ?? null, e.UpdatedAt ?? null);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateService.GetAsync for id={id}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateOutDto> CreateAsync(TemplateCreateDto dto, int createdBy, bool isSuperAdmin, Guid userCompanyId, short? userBranchId, string reason, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateService.CreateAsync called | Name={dto?.Name}, createdBy={createdBy}, isSuperAdmin={isSuperAdmin}, userCompanyId={userCompanyId}, userBranchId={userBranchId}, reason={reason}");
            try
            {
                Guard.NotNull(dto, nameof(dto));
                Guard.Positive(createdBy, nameof(createdBy));
                Guard.Reason(reason);
                Guard.Name(dto?.Name, 255, nameof(dto.Name));
                if (dto?.TemplateTypeId <= 0) throw new ArgumentException("TemplateTypeId is required.");

                // Ensure template type exists
                var tt = await _typeRepo.GetAsync(dto.TemplateTypeId, ct) ?? throw new InvalidOperationException("Template type not found.");

                // company/branch logic
                Guid companyId;
                short? branchId;
                if (isSuperAdmin)
                {
                    if (!dto.CompanyId.HasValue)
                        throw new ArgumentException("CompanyId is required for Super Admin (can be explicitly supplied).");
                    companyId = dto.CompanyId.Value;
                    branchId = dto.BranchId;
                }
                else
                {
                    // non-super-admin must inherit from user
                    companyId = userCompanyId;
                    branchId = userBranchId;
                }
                //if (await _repo.ExistsByNameAsync(dto.Name.Trim(), null, companyId, ct))
                //    throw new InvalidOperationException("Active template with same name already exists for this company.");
                if (dto.IsActive)
                {
                    bool existsActive = await _repo.ExistsActiveTemplateForTypeAsync(dto.TemplateTypeId, companyId, (short)branchId, null, ct);
                    if (existsActive)
                        throw new InvalidOperationException("Only one active template is allowed per template type for this company.");
                }
                var entity = new TemplateMaster
                {
                    TemplateTypeId = dto.TemplateTypeId,
                    Name = dto.Name.Trim(),
                    TemplateUrl = dto.TemplateUrl.Trim(),
                    CompanyId = companyId,
                    BranchId = branchId,
                    IsActive = dto.IsActive,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };

                entity = await _repo.CreateAsync(entity, reason, createdBy, ct);
                return new TemplateOutDto(entity.TemplateId, entity.Name, entity.TemplateTypeId, entity.TemplateType?.Name ?? "", entity.TemplateUrl, entity.CompanyId, entity.BranchId, entity.IsActive, null, DateTime.UtcNow, null, null);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateService.CreateAsync for Name={dto?.Name}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<TemplateOutDto> UpdateAsync(int id, TemplateUpdateDto dto, int editedBy, bool isSuperAdmin, Guid userCompanyId, short? userBranchId, string reason, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateService.UpdateAsync called | id={id}, Name={dto?.Name}, editedBy={editedBy}, isSuperAdmin={isSuperAdmin}, userCompanyId={userCompanyId}, userBranchId={userBranchId}, reason={reason}");
            try
            {
                Guard.Positive(id, nameof(id));
                Guard.NotNull(dto, nameof(dto));
                Guard.Positive(editedBy, nameof(editedBy));
                Guard.Reason(reason);
                Guard.Name(dto.Name, 255, nameof(dto.Name));

                var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Template not found.");

                // Ensure template type exists
                var tt = await _typeRepo.GetAsync(dto.TemplateTypeId, ct) ?? throw new InvalidOperationException("Template type not found.");

                Guid companyId;
                short? branchId;
                if (isSuperAdmin)
                {
                    if (!dto.CompanyId.HasValue)
                        throw new ArgumentException("CompanyId is required for Super Admin (can be explicitly supplied).");
                    companyId = dto.CompanyId.Value;
                    branchId = dto.BranchId;
                }
                else
                {
                    companyId = userCompanyId;
                    branchId = userBranchId;
                }

                //if (await _repo.ExistsByNameAsync(dto.Name.Trim(), id, companyId, ct))
                //    throw new InvalidOperationException("Active template with same name already exists for this company.");

                var old = new TemplateMaster
                {
                    TemplateId = entity.TemplateId,
                    Name = entity.Name,
                    TemplateUrl = entity.TemplateUrl,
                    TemplateTypeId = entity.TemplateTypeId,
                    CompanyId = entity.CompanyId,
                    BranchId = entity.BranchId,
                    IsActive = entity.IsActive
                };

                //entity.TemplateTypeId = dto.TemplateTypeId;
                entity.Name = dto.Name.Trim();
                entity.TemplateUrl = dto.TemplateUrl.Trim();
                entity.CompanyId = companyId;
                entity.BranchId = branchId;
                entity.IsActive = dto.IsActive;
                entity.UpdatedBy = editedBy;
                entity.UpdatedAt = DateTime.UtcNow;
                if (entity.IsActive)
                {
                    bool existsOtherActive = await _repo.ExistsActiveTemplateForTypeAsync(
                        entity.TemplateTypeId,
                        entity.CompanyId,
                        (short)entity.BranchId,
                        entity.TemplateId, // exclude self
                        ct);

                    if (existsOtherActive)
                        throw new InvalidOperationException("Only one active template is allowed per template type for this company.");
                }

                entity = await _repo.UpdateAsync(old, entity, reason, editedBy, ct);
                return new TemplateOutDto(entity.TemplateId, entity.Name, entity.TemplateTypeId, entity.TemplateType?.Name ?? "", entity.TemplateUrl, entity.CompanyId, entity.BranchId, entity.IsActive, entity.CreatedBy.ToString(), entity.CreatedAt, entity.UpdatedByNavigation?.UserName ?? null, entity.UpdatedAt ?? null);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateService.UpdateAsync for id={id}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateService.ActivateAsync called | id={id}, active={active}, editedBy={editedBy}, reason={reason}");
            try
            {
                Guard.Positive(id, nameof(id));
                Guard.Positive(editedBy, nameof(editedBy));
                Guard.Reason(reason);

                var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Template not found.");
                var old = new TemplateMaster { TemplateId = entity.TemplateId, IsActive = entity.IsActive };

                entity.IsActive = active;
                entity.UpdatedBy = editedBy;
                entity.UpdatedAt = DateTime.UtcNow;
                if (entity.IsActive)
                {
                    bool existsOtherActive = await _repo.ExistsActiveTemplateForTypeAsync(
                        entity.TemplateTypeId,
                        entity.CompanyId,
                        (short)entity.BranchId,
                        entity.TemplateTypeId,
                        ct);

                    if (existsOtherActive)
                        throw new InvalidOperationException("Another active template already exists for this template type and company.");
                }

                await _repo.ActivateAsync(old, entity, reason, editedBy, ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateService.ActivateAsync for id={id}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task DeleteAsync(int id, int editedBy, string reason, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateService.DeleteAsync called | id={id}, editedBy={editedBy}, reason={reason}");
            try
            {
                Guard.Positive(id, nameof(id));
                Guard.Positive(editedBy, nameof(editedBy));
                Guard.Reason(reason);

                var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Template not found.");
                if (!entity.IsActive) return;

                var old = new TemplateMaster { TemplateId = entity.TemplateId, IsActive = entity.IsActive };

                entity.IsActive = false;
                entity.UpdatedBy = editedBy;
                entity.UpdatedAt = DateTime.UtcNow;

                await _repo.DeleteAsync(old, entity, reason, editedBy, ct);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TemplateService.DeleteAsync for id={id}", ex);
                throw;
            }
        }
    }
}
