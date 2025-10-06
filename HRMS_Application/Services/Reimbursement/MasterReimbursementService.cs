using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Reimbursement
{
    public class MasterReimbursementService : IMasterReimbursementService
    {
        private readonly IMasterReimbursementRepo _repo;

        public MasterReimbursementService(IMasterReimbursementRepo repo)
        {
            _repo = repo;
        }

        public async Task<int> CreateAsync(ReimbursementMasterDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var entity = new ReimbursementMaster
            {
                UserId = userId,
                ReimbursementName = dto.ReimbursementName,
                CompanyId = dto.CompanyId,
                BranchId = dto.BranchId,
                Description = dto.Description,
                Amount = dto.MaxPrice,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            var id = await _repo.AddAsync(entity, cancellationToken);
            AppLogger.Info($"[Service] ReimbursementMaster {id} created by User={userId}");
            return id;
        }

        public async Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetByIdAsync(id, companyId, cancellationToken);
            if (entity == null || entity.CompanyId != companyId) throw new KeyNotFoundException("ReimbursementMaster not found");

            entity.IsActive = false;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = userId;

            await _repo.UpdateAsync(entity, cancellationToken);
            AppLogger.Info($"[Service] ReimbursementMaster {id} soft deleted by User={userId}");
        }

        public async Task<IEnumerable<ReimbursementMasterDto>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            var entities = await _repo.GetAllByCompanyAsync(companyId, cancellationToken);
            return entities.Select(e => new ReimbursementMasterDto
            {
                ReimbursementMasterId = e.ReimbursementId,
                Description = e.Description,
                MaxPrice = e.Amount,
                IsActive = e.IsActive,
                CompanyId = e.CompanyId,
                CreatedAt = e.CreatedAt,
                CreatedBy = e.CreatedBy,
                UpdatedAt = e.EditedAt,
                UpdatedBy = e.EditedBy
            });
        }

        public async Task<ReimbursementMasterDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetByIdAsync(id, companyId, cancellationToken);
            if (entity == null || entity.CompanyId != companyId) return null;

            return new ReimbursementMasterDto
            {
                ReimbursementMasterId = entity.ReimbursementId,
                Description = entity.Description,
                MaxPrice = entity.Amount,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt,
                CompanyId = entity.CompanyId,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.EditedAt,
                UpdatedBy = entity.EditedBy
            };
        }

        public async Task UpdateAsync(int id, ReimbursementMasterDto dto, Guid companyId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetByIdAsync(id, companyId, cancellationToken);
            if (entity == null || entity.CompanyId != companyId) throw new KeyNotFoundException("ReimbursementMaster not found");

            entity.ReimbursementName = dto.ReimbursementName;
            entity.Description = dto.Description;
            entity.Amount = dto.MaxPrice;
            entity.IsActive = dto.IsActive;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = userId;

            await _repo.UpdateAsync(entity, cancellationToken);
            AppLogger.Info($"[Service] ReimbursementMaster {id} updated by User={userId}");
        }
    }
}
