using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IEmployeeNoticePeriodService
    {
        Task<IEnumerable<EmployeeNoticePeriodDto>> GetAllEmployeeNoticePeriodsAsync();
        Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodAsync(int empTypeId, int? empNoticeId = null);
        Task<EmployeeNoticePeriodDto> CreateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto);
        Task<EmployeeNoticePeriodDto> UpdateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto);
        Task<bool> DeleteEmployeeNoticePeriodAsync(int empNoticeId, int deletedBy);
        Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodByEmpIdAsync(int empId);
    }
}
