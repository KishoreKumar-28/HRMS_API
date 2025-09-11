using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Masters
{
    public interface IEmployeeTypeRepository
    {
        Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync();
        Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null);
        Task<EmployeeType> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);
        Task<EmployeeType> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);
        Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy);
    }
}
