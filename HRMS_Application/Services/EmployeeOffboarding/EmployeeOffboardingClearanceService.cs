using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <inheritdoc />
    public class EmployeeOffboardingClearanceService : IEmployeeOffboardingClearanceService
    {
        private readonly IEmployeeOffboardingClearanceRepository _repo;
        private readonly IOffboardRepository _offboardRepo;

        public EmployeeOffboardingClearanceService(IEmployeeOffboardingClearanceRepository repo, IOffboardRepository offboardRepo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _offboardRepo = offboardRepo ?? throw new ArgumentNullException(nameof(offboardRepo));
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

        public async Task<EmployeeOffboardingClearanceDto> InitiateOffboardingClearanceAsync(long offboardId, int clearanceTypeId, int createdBy)
        {
            var existing = await _repo.GetAllAsync(offboardId);
            var found = existing.FirstOrDefault(c => c.ClearanceTypeId == clearanceTypeId);
            if (found != null && found.EmployeeClearanceId != 0)
                return found;

            var dto = new EmployeeOffboardingClearanceDto
            {
                OffboardId = offboardId,
                ClearanceTypeId = clearanceTypeId,
                Status = OffboardConstants.ClearanceStatusOpen,
                IsActive = true,
                CreatedBy = createdBy
            };

            return await _repo.CreateAsync(dto);
        }
    }
}
