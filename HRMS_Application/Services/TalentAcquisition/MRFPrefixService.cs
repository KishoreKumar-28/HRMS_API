using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class MRFPrefixService : IMRFPrefixService
    {
        private readonly IMRFPrefixRepo _repo;
        private readonly IAuditRepository _auditRepo;
        private readonly CurrentUserAccessor _user;

        public MRFPrefixService(IMRFPrefixRepo repo, IAuditRepository auditRepo, CurrentUserAccessor user)
        {
            _repo = repo;
            _auditRepo = auditRepo;
            _user = user;
        }

        #region Create
        public async Task<bool> CreatePrefixAsync(MrfPrefixInDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Prefix))
                throw new ArgumentException("Prefix is required.", nameof(dto.Prefix));

            // Check if prefix exists for same company
            var exists = await _repo.ExistsPrefixAsync(dto.Prefix, dto.CompanyId, ct);
            if (exists)
                throw new ArgumentException($"Prefix '{dto.Prefix}' already exists for the given company.");

            int loggedUser = _user.UserIdInt();

            var entity = new MrfPrefixMaster
            {
                Prefix = dto.Prefix.Trim().ToUpper(),
                CompanyId = dto.CompanyId,
                Sequence = 0,
                IsActive = dto.IsActive ?? true,
                CreatedBy = loggedUser,
                CreatedAt = DateTime.UtcNow
            };

            var prefixId = await _repo.CreatePrefixAsync(entity, ct);

            // Audit log for CREATE (ReasonToEdit should NOT be used here)
            var auditId = await _auditRepo.AddAsync(
                nameof(MrfPrefixMaster),
                prefixId.ToString(),
                null,
                System.Text.Json.JsonSerializer.Serialize(entity),
                "Created MRF prefix",
                loggedUser,
                ct);

          
            await _repo.UpdatePrefixAsync(entity, ct);

            return true;
        }

        #endregion

        #region Update
        public async Task<bool> UpdatePrefixAsync(MrfPrefixInDto dto, CancellationToken ct)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.PrefixId <= 0)
                throw new ArgumentException("PrefixId is required.");

            int loggedUser = _user.UserIdInt();

            var entity = await _repo.GetPrefixByIdAsync(dto.PrefixId, ct)
                ?? throw new KeyNotFoundException($"PrefixId {dto.PrefixId} not found.");

            var oldSnapshot = new MrfPrefixMaster
            {
                PrefixId = entity.PrefixId,
                Prefix = entity.Prefix,
                CompanyId = entity.CompanyId,
                Sequence = entity.Sequence,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                EditedBy = entity.EditedBy,
                EditedAt = entity.EditedAt,
               
            };

            entity.Prefix = dto.Prefix.Trim().ToUpper();
            entity.IsActive = dto.IsActive ?? entity.IsActive;
            entity.EditedBy = loggedUser;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdatePrefixAsync(entity, ct);

            // Audit log
            var auditId = await _auditRepo.AddAsync(
                nameof(MrfPrefixMaster),
                entity.PrefixId.ToString(),
                System.Text.Json.JsonSerializer.Serialize(oldSnapshot),
                System.Text.Json.JsonSerializer.Serialize(entity),
                dto.ReasonToEdit ?? "Updated MRF prefix",
                loggedUser,
                ct);

           
            await _repo.UpdatePrefixAsync(entity, ct);

            return true;
        }
        #endregion

        #region Delete
        public async Task<bool> DeletePrefixAsync(int prefixId, string? reason, CancellationToken ct)
        {
            if (prefixId <= 0)
                throw new ArgumentException("PrefixId is required.");

            int loggedUser = _user.UserIdInt();

            var entity = await _repo.GetPrefixByIdAsync(prefixId, ct)
                ?? throw new KeyNotFoundException($"PrefixId {prefixId} not found.");

            var oldSnapshot = new MrfPrefixMaster
            {
                PrefixId = entity.PrefixId,
                Prefix = entity.Prefix,
                CompanyId = entity.CompanyId,
                Sequence = entity.Sequence,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                EditedBy = entity.EditedBy,
                EditedAt = entity.EditedAt,
               
            };

            entity.IsActive = false;
            entity.EditedBy = loggedUser;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeletePrefixAsync(prefixId, loggedUser, ct);

            await _auditRepo.AddAsync(
                nameof(MrfPrefixMaster),
                prefixId.ToString(),
                System.Text.Json.JsonSerializer.Serialize(oldSnapshot),
                System.Text.Json.JsonSerializer.Serialize(entity),
                string.IsNullOrWhiteSpace(reason) ? "Deleted MRF prefix" : reason,
                loggedUser,
                ct);

            return true;
        }
        #endregion

        #region Get

        public async Task<IEnumerable<MrfPrefixLoadDto>> GetPrefixesAsync(
            Guid? companyId = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            return await _repo.GetPrefixesAsync(companyId, isActive, sortOrder, ct);
        }

        public async Task<MrfPrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct = default)
        {
            return await _repo.GetPrefixByIdAsync(prefixId, ct);
        }

        public async Task<PagedResult<MrfPrefixLoadDto>> GetPrefixesPagedAsync(
            string? searchText,
            Guid? companyId = null,
            bool? isActive = true,
            int? pageNo = null,
            int? pageSize = null,
            CancellationToken ct = default)
        {
            var data = await _repo.GetPrefixesPagedAsync(searchText, companyId, isActive, pageNo, pageSize, ct);
            return data;
        }

        #endregion

        #region Sequence Update
        public async Task<bool> UpdateSequenceAsync(Guid companyId, int sequence, CancellationToken ct)
        {
            int loggedUser = _user.UserIdInt();

            await _repo.UpdateSequenceAsync(companyId, sequence, loggedUser, ct);

            await _auditRepo.AddAsync(
                nameof(MrfPrefixMaster),
                companyId.ToString(),
                null,
                $"Updated MRF Prefix sequence to {sequence}",
                "Updated MRF prefix sequence",
                loggedUser,
                ct);

            return true;
        }
        #endregion
    }
}
