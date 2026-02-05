using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
    public interface IExitInterviewResponseRepository
    {
        Task<IEnumerable<ExitInterviewResponseDto>> GetByOffboardIdAsync(long offboardId);

        Task<IEnumerable<ExitInterviewResponseDto>> GetByEmpIdAsync(int empId);

		Task SaveAsync(long offboardId, int empId, IEnumerable<ExitInterviewResponseDto> responses, int createdBy);
    }
}
