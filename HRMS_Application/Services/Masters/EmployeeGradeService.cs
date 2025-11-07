
using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs;

namespace HRMS_Application.Services.Masters
{
    public class EmployeeGradeService : IEmployeeGradeService
    {
        public Task<EmployeeGradeDto> CreateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteEmployeeGradeAsync(int employeeGradeId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EmployeeGradeDto>> GetAllEmployeeGradesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EmployeeGradeDto>> GetByCompanyIdAsync(Guid companyId)
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeGradeDto> GetEmployeeGradeAsync(int? employeeGradeId = null)
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeGradeDto> UpdateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto)
        {
            throw new NotImplementedException();
        }
    }
}
