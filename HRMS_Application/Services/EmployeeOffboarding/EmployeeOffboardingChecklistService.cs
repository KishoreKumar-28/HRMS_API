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

        public async Task<EmployeeOffboardingChecklistDto> SaveChecklistResponseAsync(
            SaveOffboardingChecklistResponseRequestDto request,
            int updatedBy)
        {
            if (request is null)
                return new();

            if (request.ChecklistId <= 0)
                return new();

            long? employeeClearanceId = request.EmployeeClearanceId;

            if (!employeeClearanceId.HasValue && request.OffboardId.HasValue)
            {
                var clearances = await _clearanceRepo.GetAllAsync(request.OffboardId.Value);
                employeeClearanceId = clearances
                    .Select(c => c.EmployeeClearanceId)
                    .FirstOrDefault();

                if (employeeClearanceId.GetValueOrDefault() <= 0)
                    employeeClearanceId = null;
            }

            var existing = await _checklistRepo.GetByIdAsync(request.ChecklistId);

            var dto = new EmployeeOffboardingChecklistDto
            {
                ChecklistId = request.ChecklistId,
                EmployeeClearanceId = employeeClearanceId ?? existing.EmployeeClearanceId,
                ItemLabel = existing.ItemLabel,
                IsChecked = request.IsChecked,
                UpdatedBy = updatedBy,
                UpdatedAt = DateTime.UtcNow,
                IsActive = request.IsActive ?? existing.IsActive
            };

            if (existing.ChecklistId == 0)
            {
                if (!employeeClearanceId.HasValue)
                    return new();

                dto.EmployeeClearanceId = employeeClearanceId.Value;
                dto.ItemLabel = string.Empty;
                dto.IsActive = request.IsActive ?? true;
                return await _checklistRepo.CreateAsync(dto);
            }

            if (dto.EmployeeCle                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         aranceId <= 0)
                return new();

            return await _checklistRepo.UpdateAsync(dto);
        }
    }
}
