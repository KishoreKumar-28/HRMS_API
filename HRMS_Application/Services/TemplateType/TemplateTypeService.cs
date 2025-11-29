using HRMS_Application.Interfaces.TemplateType;
using HRMS_Domain.Models.DTOs.Template;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.TemplateType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.TemplateType
{
    /// <inheritdoc cref="ITemplateTypeService"/>
    public sealed class TemplateTypeService : ITemplateTypeService
    {
        private readonly ITemplateTypeRepository _repo;

        /// <inheritdoc />
        public TemplateTypeService(ITemplateTypeRepository repo)
        {
            _repo = repo;
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<TemplateTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeService.ListAsync called | IsActive={isActive}, Q={q}");
            var list = await _repo.ListAsync(isActive, q, ct);
            return list.Select(e => new TemplateTypeOutDto(e.TemplateTypeId, e.Name, e.IsActive)).ToList();
        }

        /// <inheritdoc />
        public async Task<TemplateTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeService.GetAsync called | id={id}");
            Guard.Positive(id, nameof(id));
            var e = await _repo.GetAsync(id, ct);
            return e is null ? null : new TemplateTypeOutDto(e.TemplateTypeId, e.Name, e.IsActive);
        }
        public async Task<TemplateTypeOutDto?> GetNameAsync(string name, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeService.GetNameAsync called | name={name}");
           
            var e = await _repo.GetNameAsync(name, ct);
            return e is null ? null : new TemplateTypeOutDto(e.TemplateTypeId, e.Name, e.IsActive);
        }
        /// <inheritdoc />
        public async Task<TemplateTypeOutDto> CreateAsync(TemplateTypeCreateDto dto, int createdBy, string reason, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeService.CreateAsync called | Name={dto?.Name}, createdBy={createdBy}, reason={reason}");
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reason);
            Guard.Name(dto.Name, 255, nameof(dto.Name));

            var name = dto.Name.Trim();
            if (await _repo.ExistsByNameAsync(name, null, ct))
                throw new InvalidOperationException("Active Template Type with same name already exists.");

            var entity = new TemplateTypeMaster
            {
                Name = name,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, reason, createdBy, ct);
            return new TemplateTypeOutDto(entity.TemplateTypeId, entity.Name, entity.IsActive);
        }

        /// <inheritdoc />
        public async Task<TemplateTypeOutDto> UpdateAsync(int id, TemplateTypeUpdateDto dto, int editedBy, string reason, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeService.UpdateAsync called | id={id}, Name={dto?.Name}, editedBy={editedBy}, reason={reason}");
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);
            Guard.Name(dto.Name, 255, nameof(dto.Name));

            var name = dto.Name.Trim();
            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Template Type not found.");
            if (await _repo.ExistsByNameAsync(name, id, ct))
                throw new InvalidOperationException("Active Template Type with same name already exists.");

            var old = new TemplateTypeMaster
            {
                TemplateTypeId = entity.TemplateTypeId,
                Name = entity.Name,
                IsActive = entity.IsActive
            };

            entity.Name = name;
            entity.IsActive = dto.IsActive;
            entity.UpdatedBy = editedBy;
            entity.UpdatedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, reason, editedBy, ct);
            return new TemplateTypeOutDto(entity.TemplateTypeId, entity.Name, entity.IsActive);
        }

        /// <inheritdoc />
        public async Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeService.ActivateAsync called | id={id}, active={active}, editedBy={editedBy}, reason={reason}");
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Template Type not found.");
            var old = new TemplateTypeMaster { TemplateTypeId = entity.TemplateTypeId, IsActive = entity.IsActive };

            entity.IsActive = active;
            entity.UpdatedBy = editedBy;
            entity.UpdatedAt = DateTime.UtcNow;

            await _repo.ActivateAsync(old, entity, reason, editedBy, ct);
        }

        /// <inheritdoc />
        public async Task DeleteAsync(int id, int editedBy, string reason, CancellationToken ct = default)
        {
            AppLogger.Info($"TemplateTypeService.DeleteAsync called | id={id}, editedBy={editedBy}, reason={reason}");
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Template Type not found.");
            if (!entity.IsActive) return;

            var old = new TemplateTypeMaster { TemplateTypeId = entity.TemplateTypeId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.UpdatedBy = editedBy;
            entity.UpdatedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, reason, editedBy, ct);
        }
    }
}
