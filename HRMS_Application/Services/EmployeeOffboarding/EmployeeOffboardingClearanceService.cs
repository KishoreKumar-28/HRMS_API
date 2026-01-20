using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class EmployeeOffboardingClearanceService : IEmployeeOffboardingClearanceService
    {
        private readonly IEmployeeOffboardingClearanceRepository _repo;
        private readonly IOffboardRepository _offboardRepo;

        public EmployeeOffboardingClearanceService(IEmployeeOffboardingClearanceRepository repo, IOffboardRepository offboardRepo)
        {
            _repo = repo;
            _offboardRepo = offboardRepo;
        }

        public Task<EmployeeOffboardingClearanceDto> GetByIdAsync(long employeeClearanceId)
        {
            return _repo.GetByIdAsync(employeeClearanceId);
        }

        public async Task<IEnumerable<EmployeeOffboardingClearanceDto>> GetByEmpIdAndOffboardIdAsync(int empId, long offboardId)
        {
            var offboard = await _offboardRepo.GetByIdAsync(offboardId);
            if (offboard.OffboardId == 0 || offboard.EmpId != empId)
                return Enumerable.Empty<EmployeeOffboardingClearanceDto>();

            return await _repo.GetAllAsync(offboardId);
        }
    }
}
