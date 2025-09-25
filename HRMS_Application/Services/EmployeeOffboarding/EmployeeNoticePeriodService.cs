using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class EmployeeNoticePeriodService : IEmployeeNoticePeriodService
    {
        private readonly IEmployeeNoticePeriodRepository _repository;
        private readonly HRMSDbContext _context;
        public EmployeeNoticePeriodService(IEmployeeNoticePeriodRepository repository, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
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

        public async Task<EmployeeNoticePeriodDto> UpdateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto)
        {
            var existing = await _repository.GetAllEmployeeNoticePeriodsAsync();
            if (existing.Any(x => x.EmpTypeId == employeeNoticePeriodDto.EmpTypeId))
                throw new InvalidOperationException("Employee notice period already exists for this employee type.");

            var updatedEntity = await _repository.UpdateEmployeeNoticePeriodAsync(employeeNoticePeriodDto);

            return updatedEntity;
        }
    }
}
