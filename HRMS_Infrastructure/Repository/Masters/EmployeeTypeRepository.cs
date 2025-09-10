using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Masters;

namespace HRMS_Infrastructure.Repository.Masters
{
    public class EmployeeTypeRepository : IEmployeeTypeRepository
    {
        public Task<EmployeeType> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteEmployeeTypeAsync(int leaveTypeId)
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

        public Task<EmployeeType> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto)
        {
            throw new NotImplementedException();
        }
    }
}
