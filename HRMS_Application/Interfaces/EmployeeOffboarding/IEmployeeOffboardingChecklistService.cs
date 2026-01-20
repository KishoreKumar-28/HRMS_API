using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IEmployeeOffboardingChecklistService
    {
        Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetByEmployeeClearanceIdAsync(long employeeClearanceId);
        Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetByOffboardIdAsync(long offboardId);
    }
}
