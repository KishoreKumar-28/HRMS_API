using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IExitInterviewResponseService
    {
        Task<IEnumerable<ExitInterviewResponseDto>> GetByOffboardIdAsync(long offboardId);

        Task<IEnumerable<ExitInterviewResponseDto>> GetByEmpIdAsync(int empId);

		Task<string> SaveAsync(SaveExitInterviewResponsesRequestDto request, int createdBy);
    }
}
