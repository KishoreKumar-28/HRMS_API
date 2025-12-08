using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.Data;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Masters;

namespace HRMS_Application.Services.Masters
{
    /// <summary>
    /// Implementation of the <see cref="IEmployeeTypeService"/> interface for managing employee types.
    /// </summary>
    public class EmployeeTypeService : IEmployeeTypeService
    {
        private readonly IEmployeeTypeRepository _repository;
        private readonly IUserManagementService _userManagementService;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeTypeService"/> class.
        /// </summary>
        /// <param name="repository">Repository for employee type data access.</param>
        /// <param name="userManagementService">Service for managing user-related operations.</param>
        /// <param name="leavePolicyService">Service for managing leave policy operations.</param>
        /// <param name="currentUserAccessor">Accessor for current user information.</param>
        /// <exception cref="ArgumentNullException">Thrown when any dependency is null.</exception>
        public EmployeeTypeService(IEmployeeTypeRepository repository, IUserManagementService userManagementService, ILeavePolicyService leavePolicyService, CurrentUserAccessor currentUserAccessor)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
            _leavePolicyService = leavePolicyService ?? throw new ArgumentNullException(nameof(leavePolicyService));
            _user = currentUserAccessor ?? throw new ArgumentNullException(nameof(currentUserAccessor));
        }

        /// <inheritdoc />
        public async Task<EmployeeTypeDto> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            ArgumentNullException.ThrowIfNull(employeeTypeDto);

            DataHelper.SanitizeEmployeeTypeDto(employeeTypeDto);

            if (string.IsNullOrWhiteSpace(employeeTypeDto.EmpTypeName))
                throw new ArgumentException("Employee type name cannot be empty or whitespace.", nameof(employeeTypeDto));

            var userCompanyId = _user.CompanyId();

            if (!_user.IsSuperAdmin())
            {
                // Non-SuperAdmin users can only create employee types for their own company
                // If CompanyId is null, it means it's a global employee type
                if (!employeeTypeDto.CompanyId.HasValue)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot create global employee type.");
                // If CompanyId is provided, validate it matches user's company
                if (employeeTypeDto.CompanyId.HasValue && employeeTypeDto.CompanyId.Value != userCompanyId)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot create employee type for another company.");

                // Ensure CompanyId is set to user's company
                employeeTypeDto.CompanyId = userCompanyId;
            }

            var existing = await _repository.GetAllEmployeeTypesAsync();
            bool isNameDuplicate = existing.Any(x => x.EmpTypeName.Equals(employeeTypeDto.EmpTypeName, StringComparison.OrdinalIgnoreCase));

            if (isNameDuplicate)
                throw new ArgumentException("Employee type name already exists.");

            employeeTypeDto.IsActive = true;

            var createdEntity = await _repository.CreateEmployeeTypeAsync(employeeTypeDto);

            return createdEntity;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy)
        {
            if (employeeTypeId <= 0)
                throw new ArgumentException("Employee type ID must be provided.", nameof(employeeTypeId));

            // Check if employee type exists
            var existingEmployeeType = await _repository.GetEmployeeTypeAsync(employeeTypeId) ?? throw new KeyNotFoundException("Employee type not found.");

            var userCompanyId = _user.CompanyId();
            if (!_user.IsSuperAdmin())
            {
                // Non-SuperAdmin users can only delete employee types for their own company
                // If CompanyId is null, it means it's a global employee type
                if (!existingEmployeeType.CompanyId.HasValue)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot delete global employee type.");
                // If CompanyId is provided, validate it matches user's company
                if (existingEmployeeType.CompanyId.HasValue && existingEmployeeType.CompanyId.Value != userCompanyId)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot delete employee type for another company.");
            }

            // Check if employee type is in use by users
            var usersWithEmpType = await _userManagementService.GetUserListAsync(
                userId: null,
                userName: null,
                departmentId: null,
                teamId: null,
                reportingToId: null,
                IsActive: true,
                ct: default);

            bool IsInUseEmployeePrefix = await _repository.IsEmployeeTypeInUseAsync(employeeTypeId);
            if (IsInUseEmployeePrefix)
                throw new InvalidOperationException("Cannot delete employee type that is currently in use.");
            bool isInUseByUsers = usersWithEmpType.Any(u => u.EmpTypeId == employeeTypeId);
            if (isInUseByUsers)
                throw new InvalidOperationException("Cannot delete employee type that is currently in use.");
            // Check for leave policies using this employee type
            var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(
                companyId: null,
                branchId: null,
                empTypeId: employeeTypeId,
                leaveTypeId: null);

            bool isInUseByLeavePolicy = leavePolicies.Any();

            if (isInUseByLeavePolicy)
                throw new InvalidOperationException("Cannot delete employee type that is currently in use.");

            return await _repository.DeleteEmployeeTypeAsync(employeeTypeId, deletedBy);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync()
        {
            var all = await _repository.GetAllEmployeeTypesAsync();
            return all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
        }

        /// <inheritdoc />
        public async Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null)
        {
            if (!employeeTypeId.HasValue || employeeTypeId <= 0)
                throw new ArgumentException("Valid employee type ID must be provided.", nameof(employeeTypeId));

            var employeeType = await _repository.GetEmployeeTypeAsync(employeeTypeId);
            return employeeType;
        }

        /// <inheritdoc />
        public async Task<EmployeeTypeDto> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            ArgumentNullException.ThrowIfNull(employeeTypeDto);

            DataHelper.SanitizeEmployeeTypeDto(employeeTypeDto);

            if (string.IsNullOrWhiteSpace(employeeTypeDto.EmpTypeName))
                throw new ArgumentException("Employee type name cannot be empty or whitespace.", nameof(employeeTypeDto));

            // Get existing employee type
            var existingEmployeeType = await _repository.GetEmployeeTypeAsync(employeeTypeDto.EmpTypeId);
            if (existingEmployeeType == null)
                throw new KeyNotFoundException("Employee type not found.");

            var userCompanyId = _user.CompanyId();
            if (!_user.IsSuperAdmin())
            {
                // Non-SuperAdmin users can only update employee types for their own company
                // If CompanyId is null, it means it's a global employee type
                if (!employeeTypeDto.CompanyId.HasValue)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot update global employee type.");
                // If CompanyId is provided, validate it matches user's company
                if (employeeTypeDto.CompanyId.HasValue && employeeTypeDto.CompanyId.Value != userCompanyId)
                    throw new UnauthorizedAccessException("Permission Denied. Cannot update employee type for another company.");

                // Ensure CompanyId is set to user's company
                employeeTypeDto.CompanyId = userCompanyId;
            }

            // Only check for duplicates if the value has changed
            var employeeTypes = await _repository.GetAllEmployeeTypesAsync();
            bool isNameDuplicate = !string.Equals(existingEmployeeType.EmpTypeName, employeeTypeDto.EmpTypeName, StringComparison.OrdinalIgnoreCase) &&
                                  employeeTypes.Any(x => x.EmpTypeId != employeeTypeDto.EmpTypeId &&
                                             string.Equals(x.EmpTypeName, employeeTypeDto.EmpTypeName, StringComparison.OrdinalIgnoreCase));

            if (isNameDuplicate)
                throw new ArgumentException("Employee type name already exists.");

            var updatedEntity = await _repository.UpdateEmployeeTypeAsync(employeeTypeDto);

            return updatedEntity;
        }

        /// < inheritdoc />
        public async Task<IEnumerable<EmployeeTypeDto>> GetByCompanyIdAsync(Guid companyId)
        {
            var all = await _repository.GetAllEmployeeTypesAsync();
            return all.Where(x => x.IsActive && x.CompanyId == companyId).OrderByDescending(x => x.CreatedAt);
        }
    }
}
