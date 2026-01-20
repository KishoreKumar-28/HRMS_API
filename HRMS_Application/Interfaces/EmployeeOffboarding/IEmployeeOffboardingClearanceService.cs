using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IEmployeeOffboardingClearanceService
    {
        Task<EmployeeOffboardingClearanceDto> GetByIdAsync(long employeeClearanceId);
        Task<IEnumerable<EmployeeOffboardingClearanceDto>> GetByEmpIdAndOffboardIdAsync(int empId, long offboardId);
        Task<EmployeeOffboardingClearanceDto> InitiateOffboardingClearanceAsync(long offboardId, int clearanceTypeId, int createdBy);
    }
}
