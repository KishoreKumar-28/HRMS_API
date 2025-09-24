using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public class EmployeeNoticePeriodRepository : IEmployeeNoticePeriodRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeNoticePeriodRepository(HRMSDbContext context)
        {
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

        public async Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodAsync(int empNoticeId)
        {
            throw new NotImplementedException();
        }

        public async Task<EmployeeNoticePeriodDto> UpdateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto)
        {
            throw new NotImplementedException();
        }
    }
}
