using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
    public interface IExitInterviewQuestionRepository
    {
        Task<IEnumerable<ExitInterviewQuestionDto>> GetAllAsync(Guid? companyId = null);
    }
}
