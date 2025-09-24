using HRMS_Application.Interfaces.Reimbursement;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Reimbursement
{
    public class ReimbursementService : IReimbursementService
    {
        private readonly IReimbursementRepository _repository;

        public ReimbursementService(IReimbursementRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateAsync(ReimbursementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            IQueryable<HRMS_Domain.Models.Entity.Reimbursement> qry = await _repository.QueryAsync(cancellationToken);
            var entity = new HRMS_Domain.Models.Entity.Reimbursement
            {
                EmployeeId = dto.EmployeeId,
                CompanyId = dto.CompanyId,
                BranchId = dto.BranchId,
                RoleId = dto.RoleId,
                ReimbursementId = dto.ReimbursementId,
                Amount = dto.Amount,
                Description = dto.Description,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                BillNo = dto.BillNo,
                BillDate = dto.BillDate,
                BillPeriod = dto.BillPeriod,
                DocumentUpload = dto.DocumentUpload
            };

            return await _repository.CreateAsync(entity, cancellationToken);
        }

        public async Task UpdateAsync(int id, ReimbursementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken)
                         ?? throw new KeyNotFoundException("Reimbursement not found.");

            entity.Amount = dto.Amount;
            entity.Description = dto.Description;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = userId;
            entity.BillNo = dto.BillNo;
            entity.BillDate = dto.BillDate;
            entity.BillPeriod = dto.BillPeriod;
            entity.DocumentUpload = dto.DocumentUpload;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task<ReimbursementDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return null;

            return new ReimbursementDto
            {
                EmployeeId = entity.EmployeeId,
                CompanyId = entity.CompanyId,
                BranchId = entity.BranchId,
                RoleId = entity.RoleId,
                ReimbursementId = entity.ReimbursementId,
                Amount = entity.Amount,
                Description = entity.Description,
                BillNo = entity.BillNo,
                BillDate = entity.BillDate,
                BillPeriod = entity.BillPeriod,
                DocumentUpload = entity.DocumentUpload
            };
        }

        public async Task<IEnumerable<ReimbursementDto>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            var list = await _repository.GetAllAsync(companyId, cancellationToken);
            return list.Select(entity => new ReimbursementDto
            {
                EmployeeId = entity.EmployeeId,
                CompanyId = entity.CompanyId,
                BranchId = entity.BranchId,
                RoleId = entity.RoleId,
                ReimbursementId = entity.ReimbursementId,
                Amount = entity.Amount,
                Description = entity.Description,
                BillNo = entity.BillNo,
                BillDate = entity.BillDate,
                BillPeriod = entity.BillPeriod,
                DocumentUpload = entity.DocumentUpload
            });
        }

        // Get pending reimbursements for the given user role
        public async Task<IEnumerable<ReimbursementDto>> GetPendingReimbursementsAsync(int userId, string role, CancellationToken cancellationToken = default)
        {
            var reimbursements = await _repository.GetPendingReimbursementsAsync(userId, role, cancellationToken);

            return reimbursements.Select(entity => new ReimbursementDto
            {
                EmployeeId = entity.EmployeeId,
                CompanyId = entity.CompanyId,
                BranchId = entity.BranchId,
                RoleId = entity.RoleId,
                ReimbursementId = entity.ReimbursementId,
                Amount = entity.Amount,
                Description = entity.Description,
                BillNo = entity.BillNo,
                BillDate = entity.BillDate,
                BillPeriod = entity.BillPeriod,
                DocumentUpload = entity.DocumentUpload,
                //IsActive = entity.IsActive
            });
        }

        public async Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken)
                         ?? throw new KeyNotFoundException("Reimbursement not found.");

            await _repository.DeleteAsync(id, cancellationToken);
        }

        public Task<IEnumerable<ReimbursementDto>> GetPendingReimbursementsAsync(int userId, int role, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
