using HRMS_Domain.Models.DTOs;
using HRMS_Infrastructure.Interfaces.Masters;

namespace HRMS_Infrastructure.Repository.Masters
{
    public class EmployeeGradeRepository : IEmployeeGradeRepository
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

        public Task<EmployeeGradeDto> GetEmployeeGradeAsync(int? employeeGradeId = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsEmployeeGradeInUseAsync(int employeeGradeId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeGradeDto> UpdateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto)
        {
            throw new NotImplementedException();
        }
    }
}
