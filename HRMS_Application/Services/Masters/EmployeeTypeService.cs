using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;

namespace HRMS_Application.Services.Masters
{
    public class EmployeeTypeService : IEmployeeTypeService
    {
        public Task<EmployeeTypeDto> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null)
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeTypeDto> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            throw new NotImplementedException();
        }
    }
}
