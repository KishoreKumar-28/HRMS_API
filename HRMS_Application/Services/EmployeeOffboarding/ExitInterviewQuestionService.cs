using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <summary>
    /// Provides operations for managing exit interview questions in employee offboarding.
    /// </summary>
    public sealed class ExitInterviewQuestionService : IExitInterviewQuestionService
    {
        private readonly IExitInterviewQuestionRepository _repo;

        public ExitInterviewQuestionService(IExitInterviewQuestionRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public Task<IEnumerable<ExitInterviewQuestionDto>> GetAllAsync(Guid? companyId = null)
        {
            return _repo.GetAllAsync(companyId);
        }
    }
}
