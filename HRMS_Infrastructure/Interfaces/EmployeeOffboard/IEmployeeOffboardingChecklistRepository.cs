using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    public interface IEmployeeOffboardingChecklistRepository
    {
        Task<EmployeeOffboardingChecklistDto> GetByIdAsync(long checklistId);
        Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetAllAsync(long? employeeClearanceId);
        Task<EmployeeOffboardingChecklistDto> CreateAsync(EmployeeOffboardingChecklistDto employeeOffboardingChecklistDto);
        Task<EmployeeOffboardingChecklistDto> UpdateAsync(EmployeeOffboardingChecklistDto employeeOffboardingChecklistDto);
        Task<bool> DeleteAsync(long checklistId, int deletedBy);
    }
}
