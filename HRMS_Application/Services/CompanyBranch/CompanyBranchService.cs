using HRMS_Application.Interfaces.CompanyBranch;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.CompanyBranchRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CompanyBranch
{
    public class CompanyBranchService : ICompanyBranchService
    {
        private readonly ICompanyBranchRepository _repository;
        private readonly IAuditRepository _audit;

        public CompanyBranchService(ICompanyBranchRepository repository, IAuditRepository audit)
        {
            _repository = repository;
            _audit = audit;
        }

        public async Task AddBranch(Guid companyId, string branchName, int userId, CancellationToken cancellationToken = default)
        {
            if(companyId ==Guid.Empty || string.IsNullOrEmpty(branchName))
            {
                throw new ArgumentException("Invalid branch data.");
            }

            branchName = branchName.Trim();

            bool branchExists = await _repository.BranchExists(branchName, cancellationToken);

            if (branchExists)
                throw new InvalidOperationException($"The branch '{branchName}' already exists.");


            var branch = new Branch
            {
                CompanyId = companyId,
                BranchName = branchName,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            var newValueJson = JsonSerializer.Serialize(branch);

            var auditLog = await _audit.AddAsync(TableConstants.Branch, branch.BranchId.ToString(), null, newValueJson, "New Branch Added", userId);

            branch.ReasonId = auditLog;

            await _repository.AddBranch(branch,userId);
        }

        public async Task DeleteBranch(short branchId, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            if(branchId <= 0)
            {
                throw new ArgumentException("Invalid branch data.");
            }

            var branch = await _repository.GetBranchById(branchId, cancellationToken);

            if (branch == null)
                throw new KeyNotFoundException($"Branch with ID {branchId} not found.");

            var oldValue = JsonSerializer.Serialize(branch);

            branch.IsActive = false;
            branch.EditedBy = userId;
            branch.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(branch);

            var auditlog = await _audit.AddAsync(TableConstants.Branch, branch.BranchId.ToString(), oldValue, newValue, "Branch marked as inactive (soft delete)", userId);

            await _repository.DeleteBranch(branch, userId, companyId);
        }

        public async Task<PagedResult<BranchGetDto>> GetBranches(Guid? companyId = null, short? branchId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var (branches, totalCount) = await _repository.GetBranches(companyId, branchId, pageNo, pageSize, cancellationToken);

            var result = branches.Select(b => new BranchGetDto
            {
                BranchId = b.BranchId,
                BranchName = b.BranchName,
                CompanyId = b.CompanyId,
                CompanyName = b.Company?.Name,
                CreatedAt = b.CreatedAt ?? DateTime.MinValue,
                EditedAt = b.EditedAt,
                IsActive = b.IsActive,
                CreatedByName = b.CreatedByNavigation?.UserName,
                EditedByName = b.EditedByNavigation?.UserName
            });

            return new PagedResult<BranchGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };

        }

        public async Task UpdateBranch(short branchId, Guid companyId, string branchName, int userId, CancellationToken cancellationToken = default)
        {
            if(branchId <= 0 || companyId==Guid.Empty || string.IsNullOrEmpty(branchName))
            {
                throw new ArgumentException("Invalid branch data.");
            }

            var existingBranch = await _repository.GetBranchById(branchId);

            if (existingBranch == null)
                throw new KeyNotFoundException("Branch not found.");

            bool nameExists = await _repository.BranchExists(branchName);
            if (nameExists && !string.Equals(existingBranch.BranchName, branchName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Branch name '{branchName}' already exists.");

            var oldValue = JsonSerializer.Serialize(existingBranch);

            existingBranch.BranchName = branchName.Trim();
            existingBranch.CompanyId = companyId;
            existingBranch.EditedBy = userId;
            existingBranch.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(existingBranch);


            var auditLog = await _audit.AddAsync(TableConstants.Branch, branchId.ToString(), null, newValue, "Branch Name Updated", userId);

            existingBranch.ReasonId = auditLog;

            await _repository.UpdateBranch(existingBranch, userId);
        }      
    }
}
