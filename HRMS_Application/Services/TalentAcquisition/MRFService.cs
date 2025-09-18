
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using System.Text.Json;

namespace HRMS_Application.Services.MRF
{
    public class MRFService : IMRFService
    {
        private readonly IMRFRepo _repo;
        private readonly IAuditRepository _auditRepository;

        public MRFService(IMRFRepo repo, IAuditRepository auditRepository)
        {
            _repo = repo;
            _auditRepository = auditRepository;
        }

        public async Task<PagedResult<MrfMasterDto>> GetMrfMastersAsync(
            int? mrfId, bool? isActive, int pageNo, int pageSize, CancellationToken ct)
        {
            var (items, totalCount) = await _repo.GetMrfMastersAsync(mrfId, isActive, pageNo, pageSize, ct);

            var result = items.Select(m => new MrfMasterDto
            {
                MrfId = m.Mrfid,
                ReqDate = m.ReqDate,
                PositionName = m.PositionName,
                NoOfPositions = m.NoOfPositions,
                Justification = m.Justification,
                RequiredBy = m.RequiredBy,
                IsBudgeted = m.IsBudgeted,
                CreatedAt = m.CreatedAt,
                EditedAt = m.EditedAt,
                IsActive = m.IsActive,
                RequestedByName = m.RequestedByNavigation?.UserName,
                CreatedByName = m.CreatedByNavigation?.UserName,
                EditedByName = m.EditedByNavigation?.UserName
            });

            return new PagedResult<MrfMasterDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> CreateMrfMasterAsync(MrfMasterInDto dto, int loggedInUserId, CancellationToken ct)
        {
            var entity = new Mrfmaster
            {
                ReqDate = dto.ReqDate,
                RequestedBy = dto.RequestedBy,
                PositionName = dto.PositionName,
                NoOfPositions = dto.NoOfPositions,
                Justification = dto.Justification,
                RequiredBy = dto.RequiredBy,
                IsBudgeted = dto.IsBudgeted,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.SaveAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster), entity.Mrfid.ToString(),
                null, JsonSerializer.Serialize(entity),
                "Created new MRF",
                loggedInUserId, ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> UpdateMrfMasterAsync(UpdateMrfMasterInDto dto, int loggedInUserId, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(dto.MrfId, ct)
                ?? throw new KeyNotFoundException($"MRF {dto.MrfId} not found");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.PositionName = dto.PositionName;
            entity.NoOfPositions = dto.NoOfPositions;
            entity.Justification = dto.Justification;
            entity.RequiredBy = dto.RequiredBy;
            entity.IsBudgeted = dto.IsBudgeted;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);
            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster), entity.Mrfid.ToString(),
                oldSnapshot, newSnapshot,
                "Updated MRF",
                loggedInUserId, ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteMrfMasterAsync(int mrfId, int loggedInUserId, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(mrfId, ct)
                ?? throw new KeyNotFoundException($"MRF {mrfId} not found");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);
            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster), entity.Mrfid.ToString(),
                oldSnapshot, newSnapshot,
                "Soft deleted MRF",
                loggedInUserId, ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
    }
}
