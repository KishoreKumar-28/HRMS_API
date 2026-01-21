using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IExitInterviewQuestionService
    {
        Task<IEnumerable<ExitInterviewQuestionDto>> GetAllAsync(Guid? companyId = null);
    }
}
