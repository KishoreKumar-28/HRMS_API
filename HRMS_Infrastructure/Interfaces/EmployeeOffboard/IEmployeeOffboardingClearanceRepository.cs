using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    public interface IEmployeeOffboardingClearanceRepository
    {
        Task<EmployeeOffboardingClearanceDto> GetByIdAsync(long employeeClearanceId);
        Task<IEnumerable<EmployeeOffboardingClearanceDto>> GetAllAsync(long? offboardId);
        Task<EmployeeOffboardingClearanceDto> CreateAsync(EmployeeOffboardingClearanceDto employeeOffboardingClearanceDto);
        Task<EmployeeOffboardingClearanceDto> UpdateAsync(EmployeeOffboardingClearanceDto employeeOffboardingClearanceDto);
        Task<bool> DeleteAsync(long employeeClearanceId, int deletedBy);
    }
}
