using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Data;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly ILeavePolicyRepository _policyRepository;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="LeaveTypeService"/> class.
        /// </summary>
        /// <param name="repository">Repository for leave type data access.</param>
        /// <param name="policyRepository">Repository for leave policy data access.</param>
        /// <exception cref="ArgumentNullException">Thrown when any repository is null.</exception>
        public LeaveTypeService(ILeaveTypeRepository repository, ILeavePolicyRepository policyRepository, CurrentUserAccessor currentUserAccessor)
        {
            _leaveTypeRepository = repository ?? throw new ArgumentNullException(nameof(repository));
            _policyRepository = policyRepository ?? throw new ArgumentNullException(nameof(policyRepository));
            _user = currentUserAccessor ?? throw new ArgumentNullException(nameof(currentUserAccessor));
        }

        /// <inheritdoc />
        public async Task<LeaveTypeDto> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            ArgumentNullException.ThrowIfNull(leaveTypeDto);

            DataHelper.SanitizeLeaveTypeDto(leaveTypeDto);

            var userCompanyId = _user.CompanyId();

            if (!_user.IsSuperAdmin())
            {
                // Non-SuperAdmin users can only create leave types for their own company
                // If CompanyId is null, it means it's a global leave type
                if (!leaveTypeDto.CompanyId.HasValue)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot create global leave type.");
                // If CompanyId is provided, validate it matches user's company
                if (leaveTypeDto.CompanyId.HasValue && leaveTypeDto.CompanyId.Value != userCompanyId)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot create leave type for another company.");

                // Ensure CompanyId is set to user's company
                leaveTypeDto.CompanyId = userCompanyId;
            }

            var leaveTypes = await _leaveTypeRepository.GetAllLeaveTypesAsync();

            bool isNameDuplicate = leaveTypes.Any(x => x.LeaveTypeName.Equals(leaveTypeDto.LeaveTypeName, StringComparison.OrdinalIgnoreCase));
            bool isShortCodeDuplicate = leaveTypes.Any(x => x.ShortCode.Equals(leaveTypeDto.ShortCode, StringComparison.OrdinalIgnoreCase));

            if (isNameDuplicate)
                throw new ArgumentException("Leave type name already exists.");
            if (isShortCodeDuplicate)
                throw new ArgumentException("Leave short code already exists.");

            leaveTypeDto.IsActive = true;

            var createdEntity = await _leaveTypeRepository.CreateLeaveTypeAsync(leaveTypeDto);

            return createdEntity;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteLeaveTypeAsync(int leaveTypeId, int deletedBy)
        {
            if (leaveTypeId <= 0)
                throw new ArgumentException("Leave type ID must be provided.", nameof(leaveTypeId));

            // Check If leave type exists
            var existingLeaveType = await _leaveTypeRepository.GetLeaveTypeAsync(leaveTypeId) ?? throw new KeyNotFoundException("Leave type not found.");
            
            var userCompanyId = _user.CompanyId();
            if (!_user.IsSuperAdmin())
            {
                // Non-SuperAdmin users can only delete leave types for their own company
                // If CompanyId is null, it means it's a global leave type
                if (!existingLeaveType.CompanyId.HasValue)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot delete global leave type.");
                // If CompanyId is provided, validate it matches user's company
                if (existingLeaveType.CompanyId.HasValue && existingLeaveType.CompanyId.Value != userCompanyId)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot delete leave type for another company.");
            }

            // Check if leave type is in use
            var leavePolicies = await _policyRepository.GetAllLeavePolicyAsync();
            bool isInUse = leavePolicies.Any(lp => lp.LeaveTypeId == leaveTypeId);

            if (isInUse)
                throw new InvalidOperationException("Cannot delete leave type that is currently in use.");

            return await _leaveTypeRepository.DeleteLeaveTypeAsync(leaveTypeId, deletedBy);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync()
        {
            var all = await _leaveTypeRepository.GetAllLeaveTypesAsync();
            return all.Where(x => x.IsActive).OrderBy(x => x.LeaveTypeName);
        }

        /// <inheritdoc />
        public async Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null)
        {
            if (!leaveTypeId.HasValue)
                throw new ArgumentException("Leave type ID must be provided.", nameof(leaveTypeId));

            // Check If leave type exists
            var leaveType = await _leaveTypeRepository.GetLeaveTypeAsync(leaveTypeId) ?? throw new KeyNotFoundException("Leave type not found.");

            if (leaveType.LeaveTypeId <= 0)
                throw new KeyNotFoundException("Leave type not found.");

            return leaveType;
        }

        /// <inheritdoc />
        public async Task<LeaveTypeDto> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            ArgumentNullException.ThrowIfNull(leaveTypeDto);

            DataHelper.SanitizeLeaveTypeDto(leaveTypeDto);

            // Check If leave type exists
            var existingLeaveType = await _leaveTypeRepository.GetLeaveTypeAsync(leaveTypeDto.LeaveTypeId) ?? throw new KeyNotFoundException("Leave type not found.");

            var userCompanyId = _user.CompanyId();
            if (!_user.IsSuperAdmin())
            {
                // Non-SuperAdmin users can only update leave types for their own company
                // If CompanyId is null, it means it's a global leave type
                if (!leaveTypeDto.CompanyId.HasValue)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot update global leave type.");
                // If CompanyId is provided, validate it matches user's company
                if (leaveTypeDto.CompanyId.HasValue && leaveTypeDto.CompanyId.Value != userCompanyId)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot update leave type for another company.");

                // Ensure CompanyId is set to user's company
                leaveTypeDto.CompanyId = userCompanyId;
            }

            var leaveTypes = await _leaveTypeRepository.GetAllLeaveTypesAsync();

            // Only check for duplicates if the value has changed
            bool isNameDuplicate = !string.Equals(existingLeaveType.LeaveTypeName, leaveTypeDto.LeaveTypeName, StringComparison.OrdinalIgnoreCase) &&
                                  leaveTypes.Any(x => x.LeaveTypeId != leaveTypeDto.LeaveTypeId &&
                                             string.Equals(x.LeaveTypeName, leaveTypeDto.LeaveTypeName, StringComparison.OrdinalIgnoreCase));

            bool isShortCodeDuplicate = !string.Equals(existingLeaveType.ShortCode, leaveTypeDto.ShortCode, StringComparison.OrdinalIgnoreCase) &&
                                       leaveTypes.Any(x => x.LeaveTypeId != leaveTypeDto.LeaveTypeId &&
                                                  string.Equals(x.ShortCode, leaveTypeDto.ShortCode, StringComparison.OrdinalIgnoreCase));


            if (isNameDuplicate)
                throw new ArgumentException("Leave type name already exists.");
            if (isShortCodeDuplicate)
                throw new ArgumentException("Leave short code already exists.");

            var updatedEntity = await _leaveTypeRepository.UpdateLeaveTypeAsync(leaveTypeDto);

            return updatedEntity;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<LeaveTypeDto>> GetByCompanyIdAsync(Guid companyId)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Company ID must be provided.", nameof(companyId));

            var all = await _leaveTypeRepository.GetAllLeaveTypesAsync();
            return all.Where(x => x.IsActive && x.CompanyId == companyId).OrderBy(x => x.LeaveTypeName);
        }
    }
}
