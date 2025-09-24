using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs;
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
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteEmployeeNoticePeriodAsync(int empNoticeId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<EmployeeNoticePeriodDto>> GetAllEmployeeNoticePeriodsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodAsync(int empNoticeId)
        {
            throw new NotImplementedException();
        }

        public async Task<EmployeeNoticePeriodDto> UpdateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto)
        {
            throw new NotImplementedException();
        }
    }
}
