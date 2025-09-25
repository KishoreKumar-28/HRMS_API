using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    public interface IEmployeeOffboardingRepository
    {
        Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId);
        Task<IEnumerable<EmployeeOffboardDto>> GetAllAsync(int? empId, string? state);
        Task<EmployeeOffboardDto> CreateEmployeeOffboardAsync(EmployeeOffboardDto employeeOffboardDto);
        Task<EmployeeOffboardDto> UpdateEmployeeOffboardAsync(EmployeeOffboardDto employeeOffboardDto);
    }
}
