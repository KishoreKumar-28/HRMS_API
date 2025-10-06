using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Reimbursement
{
    public class MasterReimbursementService : IMasterReimbursementService
    {
        private readonly IMasterReimbursementRepo _repo;
        private readonly CurrentUserAccessor _currentUser;

        public MasterReimbursementService(IMasterReimbursementRepo repo, CurrentUserAccessor currentUser)
        {
            _repo = repo;
            _currentUser = currentUser;
        }

        public async Task<int> CreateAsync(ReimbursementMasterDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _currentUser.UserIdInt();
            var companyId = _currentUser.CompanyId();

            var entity = new ReimbursementMaster
            {
                UserId = userId,
                ReimbursementName = dto.ReimbursementName,
                CompanyId = companyId,
                Description = dto.Description,
                Amount = dto.MaxPrice,
                CreatedBy = userId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var id = await _repo.AddAsync(entity, cancellationToken);
            AppLogger.Info($"[Service] ReimbursementMaster {id} created by User={userId}");
            return id;
        }

        public async Task<IEnumerable<ReimbursementMasterDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var companyId = _currentUser.CompanyId();
            var entities = await _repo.GetAllByCompanyAsync(companyId, cancellationToken);

            return entities.Select(e => new ReimbursementMasterDto
            {
                ReimbursementName = e.ReimbursementName,
                Description = e.Description,
                MaxPrice = e.Amount
            });

        }

        public async Task<ReimbursementMasterDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var companyId = _currentUser.CompanyId();
            var entity = await _repo.GetByIdAsync(id, companyId, cancellationToken);
            if (entity == null) return null;

            return new ReimbursementMasterDto
            {
                ReimbursementName = entity.ReimbursementName,
                Description = entity.Description,
                MaxPrice = entity.Amount
            };
        }

        public async Task UpdateAsync(int id, ReimbursementMasterDto dto, CancellationToken cancellationToken = default)
        {
            var companyId = _currentUser.CompanyId();
            var userId = _currentUser.UserIdInt();

            var entity = await _repo.GetByIdAsync(id, companyId, cancellationToken);
            if (entity == null) throw new KeyNotFoundException("ReimbursementMaster not found");

            entity.ReimbursementName = dto.ReimbursementName;
            entity.Description = dto.Description;
            entity.Amount = dto.MaxPrice;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = userId;

            await _repo.UpdateAsync(entity, cancellationToken);
            AppLogger.Info($"[Service] ReimbursementMaster {id} updated by User={userId}");
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var companyId = _currentUser.CompanyId();
            var userId = _currentUser.UserIdInt();

            var entity = await _repo.GetByIdAsync(id, companyId, cancellationToken);
            if (entity == null) throw new KeyNotFoundException("ReimbursementMaster not found");

            entity.IsActive = false;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = userId;

            await _repo.UpdateAsync(entity, cancellationToken);
            AppLogger.Info($"[Service] ReimbursementMaster {id} soft deleted by User={userId}");
        }
    }
}
