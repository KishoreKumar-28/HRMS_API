using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public sealed class ExitInterviewResponseService : IExitInterviewResponseService
    {
        private readonly IExitInterviewResponseRepository _repo;

        public ExitInterviewResponseService(IExitInterviewResponseRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public async Task<IEnumerable<ExitInterviewResponseDto>> GetByOffboardIdAsync(long offboardId)
        {
            if (offboardId <= 0)
            {
                AppLogger.Warn($"Invalid offboardId for exit interview responses. offboardId={offboardId}");
                throw new ArgumentException("Invalid request.", nameof(offboardId));
            }

            return await _repo.GetByOffboardIdAsync(offboardId);
        }

        public async Task<IEnumerable<ExitInterviewResponseDto>> GetByEmpIdAsync(int empId)
        {
            if (empId <= 0)
            {
                AppLogger.Warn($"Invalid empId for exit interview responses. empId={empId}");
                throw new ArgumentException("Invalid request.", nameof(empId));
            }

            return await _repo.GetByEmpIdAsync(empId);
        }
    }
}
