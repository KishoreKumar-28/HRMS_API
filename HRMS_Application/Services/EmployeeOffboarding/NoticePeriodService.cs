using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <inheritdoc />
    /// <summary>
    /// Provides operations for managing employee notice periods in offboarding.
    /// </summary>
    public sealed class NoticePeriodService : INoticePeriodService
    {
        private readonly INoticePeriodRepository _repository;
        private readonly IUserManagementService _userManagementService;
        private readonly HRMSDbContext _context;
        public NoticePeriodService(INoticePeriodRepository repository, HRMSDbContext context, IUserManagementService userManagementService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
        }

        public async Task<EmployeeNoticePeriodDto> CreateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto)
        {
            var existing = await _repository.GetAllEmployeeNoticePeriodsAsync();
            if (existing.Any(x => x.EmpTypeId == employeeNoticePeriodDto.EmpTypeId))
                throw new InvalidOperationException("Employee notice period already exists for this employee type.");

            employeeNoticePeriodDto.IsActive = true;

            var createdEntity = await _repository.CreateEmployeeNoticePeriodAsync(employeeNoticePeriodDto);

            return createdEntity;
        }

        public async Task<bool> DeleteEmployeeNoticePeriodAsync(int empNoticeId, int deletedBy)
        {
            // TODO: Allow delete only if it is not in use
            return await _repository.DeleteEmployeeNoticePeriodAsync(empNoticeId, deletedBy);
        }

        public async Task<IEnumerable<EmployeeNoticePeriodDto>> GetAllEmployeeNoticePeriodsAsync()
        {
            var all = await _repository.GetAllEmployeeNoticePeriodsAsync();
            return all.Where(x => x.IsActive);
        }

        public async Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodAsync(int empTypeId, int? empNoticeId = null)
        {
            var employeeNoticePeriod = await _repository.GetEmployeeNoticePeriodAsync(empTypeId, empNoticeId);
            return employeeNoticePeriod;
        }

        public async Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodByEmpIdAsync(int empId)
        {
            var employee = await _userManagementService.GetUserListAsync(userId: empId) ?? throw new InvalidOperationException("Employee not found.");
            var empTypeId = employee?.FirstOrDefault()?.EmpTypeId ?? 0;

            var employeeNoticePeriod = await _repository.GetEmployeeNoticePeriodAsync(empTypeId);
            return employeeNoticePeriod;
        }

        public async Task<EmployeeNoticePeriodDto> UpdateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto)
        {
            // Validate that the record being updated exists
            if (employeeNoticePeriodDto.EmpNoticeId <= 0)
                throw new ArgumentException("Invalid Employee Notice Period ID. Cannot update a record without a valid ID.", nameof(employeeNoticePeriodDto.EmpNoticeId));

            // Get all existing notice periods
            var existing = await _repository.GetAllEmployeeNoticePeriodsAsync();
            
            // Check for duplicate: Exclude the current record being edited (by EmpNoticeId)
            // Only check for other active records with the same EmpTypeId
            var duplicateExists = existing.Any(x => 
                x.EmpTypeId == employeeNoticePeriodDto.EmpTypeId 
                && x.EmpNoticeId != employeeNoticePeriodDto.EmpNoticeId 
                && x.IsActive);

            if (duplicateExists)
            {
                var conflictingRecord = existing.First(x => 
                    x.EmpTypeId == employeeNoticePeriodDto.EmpTypeId 
                    && x.EmpNoticeId != employeeNoticePeriodDto.EmpNoticeId 
                    && x.IsActive);
                
                throw new InvalidOperationException(
                    $"Cannot update: Another active notice period already exists for this employee type. Please deactivate or delete the existing record before creating a new one.");
            }

            var updatedEntity = await _repository.UpdateEmployeeNoticePeriodAsync(employeeNoticePeriodDto);

            return updatedEntity;
        }
    }
}
