using HRMS_Application.Interfaces.CostCenter;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.CostCenter;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.CostCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CostCenter
{
    public class CostCenterService : ICostCenterService
    {
        private readonly ICostCenterRepository _repo;
        private readonly IAuditRepository _audit;

        public CostCenterService(ICostCenterRepository repo, IAuditRepository audit)
        {
            _repo = repo;
            _audit = audit;
        }

        public async Task AddAsync(CostCenterDto dto, int userId, CancellationToken ct)
        {
            if (await _repo.ExistsByNameAsync(dto.CompanyId, dto.CostCenterName, null, ct))
                throw new InvalidOperationException("Cost Center name already exists.");
            
            if (await _repo.ExistsByCodeAsync(dto.CompanyId, dto.CostCenterCode, null, ct))
                throw new InvalidOperationException("Cost Center code already exists.");

            var entity = new HRMS_Domain.Models.Entity.CostCenter
            {
                CostCenterName = dto.CostCenterName,
                CostCenterCode = dto.CostCenterCode,
                CompanyId = dto.CompanyId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddAsync(entity, ct);

            await _audit.AddAsync(
                TableConstants.CostCenter,
                entity.CostCenterId.ToString(),
                null,
                entity,
                "Cost center created",
                userId,
                ct
                );
        }

        public async Task UpdateAsync(CostCenterDto dto, int userId, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(dto.CostCenterId.Value, ct)
            ?? throw new KeyNotFoundException("Cost Center not found");

            if (await _repo.ExistsByNameAsync(entity.CompanyId, dto.CostCenterName, dto.CostCenterId, ct))
                throw new InvalidOperationException("Cost center name already exists.");
            
            if (await _repo.ExistsByCodeAsync(entity.CompanyId, dto.CostCenterCode, dto.CostCenterId, ct))
                throw new InvalidOperationException("Cost center code already exists.");

            var old = new
            {
                entity.CostCenterName,
                entity.CostCenterCode
            };

            entity.CostCenterName = dto.CostCenterName;
            entity.CostCenterCode = dto.CostCenterCode;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync(
                TableConstants.CostCenter,
                entity.CostCenterId.ToString(),
                old,
                entity,
                "Cost center updated",
                userId,
                ct
                );


        }

        public async Task<List<CostCenterGetDto>> GetByCompanyAsync(Guid companyId, CancellationToken ct)
        {
            var list = await _repo.GetByCompanyAsync(companyId, ct);

            return list.Select(c => new CostCenterGetDto
            {
                CostCenterId = c.CostCenterId,
                CostCenterName = c.CostCenterName,
                CostCenterCode = c.CostCenterCode,
                CompanyId = c.CompanyId,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task SoftDeleteAsync(long costCenterId, int userId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(costCenterId, ct)
                ?? throw new KeyNotFoundException("Cost Center not found");

            if (entity.IsActive == false)
                throw new InvalidOperationException("This cost center is already deleted.");

            var oldValue = new
            {
                entity.IsActive,
                entity.EditedBy,
                entity.EditedAt
            };

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.SoftDeleteAsync(costCenterId, ct);

            await _audit.AddAsync(
                TableConstants.CostCenter,
                costCenterId.ToString(),
                oldValue,
                entity,
                "Cost Center soft deleted",
                userId,
                ct
                );
        }
    }
}
