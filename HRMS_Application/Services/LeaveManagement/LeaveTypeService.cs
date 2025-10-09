using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <summary>
    /// Implementation of the <see cref="ILeaveTypeService"/> interface for managing leave types.
    /// </summary>
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly ILeavePolicyRepository _policyRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="LeaveTypeService"/> class.
        /// </summary>
        /// <param name="repository">Repository for leave type data access.</param>
        /// <param name="policyRepository">Repository for leave policy data access.</param>
        /// <exception cref="ArgumentNullException">Thrown when any repository is null.</exception>
        public LeaveTypeService(ILeaveTypeRepository repository, ILeavePolicyRepository policyRepository)
        {
            _leaveTypeRepository = repository ?? throw new ArgumentNullException(nameof(repository));
            _policyRepository = policyRepository ?? throw new ArgumentNullException(nameof(policyRepository));
        }

        /// <inheritdoc />
        public async Task<LeaveTypeDto> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            ArgumentNullException.ThrowIfNull(leaveTypeDto);

            // Sanitize the leavetype name and short code
            leaveTypeDto.LeaveTypeName = leaveTypeDto.LeaveTypeName.Trim();
            leaveTypeDto.ShortCode = leaveTypeDto.ShortCode.Trim().ToUpper();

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
            return all.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
        }

        /// <inheritdoc />
        public async Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null)
        {
            if (!leaveTypeId.HasValue)
                throw new ArgumentException("Leave type ID must be provided.", nameof(leaveTypeId));

            var leaveType = await _leaveTypeRepository.GetLeaveTypeAsync(leaveTypeId);
            return leaveType;
        }

        /// <inheritdoc />
        public async Task<LeaveTypeDto> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            ArgumentNullException.ThrowIfNull(leaveTypeDto);

            // Sanitize the leavetype name and short code
            leaveTypeDto.LeaveTypeName = leaveTypeDto.LeaveTypeName.Trim();
            leaveTypeDto.ShortCode = leaveTypeDto.ShortCode.Trim().ToUpper();

            var leaveTypes = await _leaveTypeRepository.GetAllLeaveTypesAsync();

            // Get existing leave type
            var existingLeaveType = await _leaveTypeRepository.GetLeaveTypeAsync(leaveTypeDto.LeaveTypeId);
            if (existingLeaveType == null)
                throw new ArgumentException($"Leave type with ID {leaveTypeDto.LeaveTypeId} not found.");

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
    }
}
