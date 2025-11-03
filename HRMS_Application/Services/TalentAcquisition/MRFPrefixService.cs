using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class MRFPrefixService : IMRFPrefixService
    {
        private readonly IMRFPrefixRepo _repo;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _user;

        public MRFPrefixService(IMRFPrefixRepo repo, IAuditRepository audit, CurrentUserAccessor user)
        {
            _repo = repo;
            _audit = audit;
            _user = user;
        }

        public async Task<bool> CreatePrefixAsync(MrfPrefixInDto dto, CancellationToken ct)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var exists = await _repo.ExistsPrefixAsync(dto.Prefix, dto.CompanyId, ct);
            if (exists)
                throw new ArgumentException($"Prefix '{dto.Prefix}' already exists for the given company.");

            var entity = new MrfPrefixMaster
            {
                Prefix = dto.Prefix.Trim().ToUpper(),
                CompanyId = dto.CompanyId,
                Sequence = 0,
                IsActive = dto.IsActive ?? true,
                CreatedBy = _user.UserIdInt(),
                CreatedAt = DateTime.UtcNow
            };

            var id = await _repo.CreatePrefixAsync(entity, ct);

            await _audit.AddAsync(
                nameof(MrfPrefixMaster),
                id.ToString(),
                null,
                System.Text.Json.JsonSerializer.Serialize(entity),
                dto.ReasonToEdit ?? "Created MRF prefix",
                _user.UserIdInt(),
                ct);

            return true;
        }

        public async Task<bool> UpdatePrefixAsync(MrfPrefixInDto dto, CancellationToken ct)
        {
            var entity = await _repo.GetPrefixByIdAsync(dto.PrefixId, ct)
                ?? throw new KeyNotFoundException($"PrefixId {dto.PrefixId} not found.");

            var oldData = System.Text.Json.JsonSerializer.Serialize(entity);

            entity.Prefix = dto.Prefix.Trim().ToUpper();
            entity.IsActive = dto.IsActive ?? entity.IsActive;
            entity.EditedBy = _user.UserIdInt();
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdatePrefixAsync(entity, ct);

            await _audit.AddAsync(
                nameof(MrfPrefixMaster),
                entity.PrefixId.ToString(),
                oldData,
                System.Text.Json.JsonSerializer.Serialize(entity),
                dto.ReasonToEdit ?? "Updated MRF prefix",
                _user.UserIdInt(),
                ct);

            return true;
        }

        public async Task<bool> DeletePrefixAsync(int prefixId, string? reason, CancellationToken ct)
        {
            var entity = await _repo.GetPrefixByIdAsync(prefixId, ct)
                ?? throw new KeyNotFoundException($"PrefixId {prefixId} not found.");

            await _repo.DeletePrefixAsync(prefixId, _user.UserIdInt(), ct);

            await _audit.AddAsync(
                nameof(MrfPrefixMaster),
                prefixId.ToString(),
                System.Text.Json.JsonSerializer.Serialize(entity),
                null,
                reason ?? "Deleted MRF prefix",
                _user.UserIdInt(),
                ct);

            return true;
        }

        public async Task<MrfPrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct)
            => await _repo.GetPrefixByIdAsync(prefixId, ct);

        public async Task<PagedResult<MrfPrefixLoadDto>> GetPrefixesPagedAsync(
            string? searchText, Guid? companyId, bool? isActive, int? pageNo, int? pageSize, CancellationToken ct)
            => await _repo.GetPrefixesPagedAsync(searchText, companyId, isActive, pageNo, pageSize, ct);
    }
}
