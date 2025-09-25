using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    public interface IEmployeeNoticePeriodRepository
    {
        Task<IEnumerable<EmployeeNoticePeriodDto>> GetAllEmployeeNoticePeriodsAsync();
        Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodAsync(int empTypeId, int? empNoticeId = null);
        Task<EmployeeNoticePeriodDto> CreateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto);
        Task<EmployeeNoticePeriodDto> UpdateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto);
        Task<bool> DeleteEmployeeNoticePeriodAsync(int empNoticeId, int deletedBy);
    }
}
