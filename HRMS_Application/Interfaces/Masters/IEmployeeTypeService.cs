using HRMS_Domain.Models.DTOs.Masters;

namespace HRMS_Application.Interfaces.Masters
{
    public interface IEmployeeTypeService
    {
        Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync();
        Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null);
        Task<EmployeeTypeDto> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);
        Task<EmployeeTypeDto> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);
        Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy);
    }
}
