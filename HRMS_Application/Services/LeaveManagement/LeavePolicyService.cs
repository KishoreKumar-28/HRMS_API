using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.Data;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
    public class LeavePolicyService : ILeavePolicyService
    {
        private readonly ILeavePolicyRepository _repository;
        private readonly HRMSDbContext _context;
        private readonly IMaritalStatusMasterService _maritalStatusMasterService;

        public LeavePolicyService(ILeavePolicyRepository repository, HRMSDbContext context, IMaritalStatusMasterService maritalStatusMasterService)
        {
            _repository = repository;
            _context = context;
            _maritalStatusMasterService = maritalStatusMasterService;
        }

        /// <inheritdoc />
        public async Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            ArgumentNullException.ThrowIfNull(leavePolicyDto, nameof(leavePolicyDto));

            DataHelper.SanitizeLeavePolicyDto(leavePolicyDto);

            // Validation: Validate employee type and leave type exist in the system
            var empTypeExists = await _context.EmployeeTypes.FindAsync(leavePolicyDto.EmpTypeId);
            if (empTypeExists == null)
            {
                throw new KeyNotFoundException("The specified employee type does not exist.");
            }

            var leaveTypeExists = await _context.LeaveTypes.FindAsync(leavePolicyDto.LeaveTypeId);
            if (leaveTypeExists == null)
            {
                throw new KeyNotFoundException("The specified leave type does not exist.");
            }

            // Validation: Validate Company exists in the system
            var companyExists = await _context.Companies.FindAsync(leavePolicyDto.CompanyId);
            if (companyExists == null)
            {
                throw new KeyNotFoundException("The specified company does not exist.");
            }

            // Validate branch exists (if specified)
            if (leavePolicyDto.BranchId.HasValue)
            {
                var branchExists = await _context.Branches.FindAsync(leavePolicyDto.BranchId.Value);
                if (branchExists == null)
                {
                    throw new KeyNotFoundException($"The branch with ID {leavePolicyDto.BranchId.Value} does not exist.");
                }

                // Optional: Validate that branch belongs to the specified company
                if (branchExists.CompanyId != leavePolicyDto.CompanyId)
                {
                    throw new InvalidOperationException($"The branch with ID {leavePolicyDto.BranchId.Value} does not belong to the specified company.");
                }
            }

            // Validation: Check if a leave policy already exists for the given employee type and leave type
            var existingPolicy = await _repository.GetLeavePolicyAsync(leavePolicyDto.CompanyId, leavePolicyDto.BranchId, leavePolicyDto.EmpTypeId, leavePolicyDto.LeaveTypeId);
            if (existingPolicy != null && existingPolicy.Any())
            {
                throw new InvalidOperationException($"A leave policy already exists for the given employee type and leave type for this company (ID: {leavePolicyDto.CompanyId}) or branch (ID: {leavePolicyDto.BranchId})");
            }

            // Validation: Check if the Marital Status exists (if specified)
            if (leavePolicyDto.MaritalStatusIds != null && leavePolicyDto.MaritalStatusIds.Count != 0)
            {
                var allMaritalStatuses = await _maritalStatusMasterService.GetAllMaritalStatusesAsync();
                var validIds = allMaritalStatuses.Select(ms => ms.MaritalStatusId).ToHashSet();
                var invalidIds = leavePolicyDto.MaritalStatusIds.Where(id => !validIds.Contains(id)).ToList();

                if (invalidIds.Count != 0)
                {
                    throw new KeyNotFoundException($"The specified marital status IDs '{string.Join(",", invalidIds)}' do not exist.");
                }
            }

            // Validation: If expiry type is 'Never', expiry period must be null
            if (leavePolicyDto.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
            {
                leavePolicyDto.ExpiryPeriod = null;
            }
            else
            {
                if (!leavePolicyDto.ExpiryPeriod.HasValue || leavePolicyDto.ExpiryPeriod.Value <= 0)
                {
                    throw new Exception("Leave policy expiry period must be greater than 0 when expiry type is 'In Days'");
                }
            }

            // Validation: If carry forward type is 'None', carry forward expiry must be null
            if (leavePolicyDto.CarryForwardType == LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_None))
            {
                leavePolicyDto.CarryForwardExpiry = null;
            }
            else
            {
                if (!leavePolicyDto.CarryForwardExpiry.HasValue || leavePolicyDto.CarryForwardExpiry.Value <= 0)
                {
                    throw new Exception("Carry forward expiry must be greater than 0 when carry forward type is not 'None'");
                }

                if (leavePolicyDto.CarryForwardType != LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_None) && leavePolicyDto.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
                {
                    throw new InvalidOperationException("Carry forward is not allowed when leave expiry type is set to 'Never'. Please either disable carry forward or set an expiration policy for leaves.");
                }
            }

            var createdEntity = await _repository.CreateLeavePolicyAsync(leavePolicyDto);

            return createdEntity;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteLeavePolicyAsync(long leavePolicyId, int deletedBy)
        {
            // TODO: Allow delete only if leave policy is not in use
            return await _repository.DeleteLeavePolicyAsync(leavePolicyId, deletedBy);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync()
        {
            var leavePolicies = await _repository.GetAllLeavePolicyAsync();

            return leavePolicies.OrderByDescending(x => x.CreatedAt);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? leaveTypeId = null)
        {
            var leavePolicies = await _repository.GetLeavePolicyAsync(companyId, branchId, empTypeId, leaveTypeId);

            return leavePolicies.OrderByDescending(x => x.CreatedAt);
        }

        /// <inheritdoc />
        public async Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId)
        {
            return await _repository.GetLeavePolicyByIdAsync(leavePolicyId);
        }

        /// <inheritdoc />
        public async Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            ArgumentNullException.ThrowIfNull(leavePolicyDto, nameof(leavePolicyDto));

            DataHelper.SanitizeLeavePolicyDto(leavePolicyDto);

            // Validation: Validate employee type and leave type exist in the system
            var empTypeExists = await _context.EmployeeTypes.FindAsync(leavePolicyDto.EmpTypeId);
            if (empTypeExists == null)
            {
                throw new KeyNotFoundException("The specified employee type does not exist.");
            }

            var leaveTypeExists = await _context.LeaveTypes.FindAsync(leavePolicyDto.LeaveTypeId);
            if (leaveTypeExists == null)
            {
                throw new KeyNotFoundException("The specified leave type does not exist.");
            }

            // Validation: Validate Company exists in the system
            var companyExists = await _context.Companies.FindAsync(leavePolicyDto.CompanyId);
            if (companyExists == null)
            {
                throw new KeyNotFoundException("The specified company does not exist.");
            }

            // Validate branch exists (if specified)
            if (leavePolicyDto.BranchId.HasValue)
            {
                var branchExists = await _context.Branches.FindAsync(leavePolicyDto.BranchId.Value);
                if (branchExists == null)
                {
                    throw new KeyNotFoundException($"The branch with ID {leavePolicyDto.BranchId.Value} does not exist.");
                }

                // Optional: Validate that branch belongs to the specified company
                if (branchExists.CompanyId != leavePolicyDto.CompanyId)
                {
                    throw new InvalidOperationException($"The branch with ID {leavePolicyDto.BranchId.Value} does not belong to the specified company.");
                }
            }

            // Validation: Check if the Marital Status exists (if specified)
            if (leavePolicyDto.MaritalStatusIds != null && leavePolicyDto.MaritalStatusIds.Count != 0)
            {
                var allMaritalStatuses = await _maritalStatusMasterService.GetAllMaritalStatusesAsync();
                var validIds = allMaritalStatuses.Select(ms => ms.MaritalStatusId).ToHashSet();
                var invalidIds = leavePolicyDto.MaritalStatusIds.Where(id => !validIds.Contains(id)).ToList();

                if (invalidIds.Count != 0)
                {
                    throw new KeyNotFoundException($"The specified marital status IDs '{string.Join(",", invalidIds)}' do not exist.");
                }
            }

            // Validation: If expiry type is 'Never', expiry period must be null
            if (leavePolicyDto.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
            {
                leavePolicyDto.ExpiryPeriod = null;
            }
            else
            {
                if (!leavePolicyDto.ExpiryPeriod.HasValue || leavePolicyDto.ExpiryPeriod.Value <= 0)
                {
                    throw new Exception("Leave policy expiry period must be greater than 0 when expiry type is 'In Days'");
                }
            }

            // Validation: If carry forward type is 'None', carry forward expiry must be null
            if (leavePolicyDto.CarryForwardType == LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_None))
            {
                leavePolicyDto.CarryForwardExpiry = null;
            }
            else
            {
                if (!leavePolicyDto.CarryForwardExpiry.HasValue || leavePolicyDto.CarryForwardExpiry.Value <= 0)
                {
                    throw new Exception("Carry forward expiry must be greater than 0 when carry forward type is not 'None'");
                }

                if (leavePolicyDto.CarryForwardType != LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_None) && leavePolicyDto.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
                {
                    throw new InvalidOperationException("Carry forward is not allowed when leave expiry type is set to 'Never'. Please either disable carry forward or set an expiration policy for leaves.");
                }
            }

            var updatedEntity = await _repository.UpdateLeavePolicyAsync(leavePolicyDto);

            return updatedEntity;
        }
    }
}