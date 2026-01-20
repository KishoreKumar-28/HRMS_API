using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class EmployeeOffboardingChecklistService : IEmployeeOffboardingChecklistService
    {
        private readonly IEmployeeOffboardingChecklistRepository _checklistRepo;
        private readonly IEmployeeOffboardingClearanceRepository _clearanceRepo;

        public EmployeeOffboardingChecklistService(
            IEmployeeOffboardingChecklistRepository checklistRepo,
            IEmployeeOffboardingClearanceRepository clearanceRepo)
        {
            _checklistRepo = checklistRepo;
            _clearanceRepo = clearanceRepo;
        }

        public Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetByEmployeeClearanceIdAsync(long employeeClearanceId)
        {
            return _checklistRepo.GetAllAsync(employeeClearanceId);
        }

        public async Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetByOffboardIdAsync(long offboardId)
        {
            var clearances = await _clearanceRepo.GetAllAsync(offboardId);
            var ids = clearances.Select(c => c.EmployeeClearanceId).ToList();

            if (ids.Count == 0)
                return Enumerable.Empty<EmployeeOffboardingChecklistDto>();

            var results = new List<EmployeeOffboardingChecklistDto>();
            foreach (var id in ids)
            {
                var items = await _checklistRepo.GetAllAsync(id);
                results.AddRange(items);
            }

            return results;
        }
    }
}
