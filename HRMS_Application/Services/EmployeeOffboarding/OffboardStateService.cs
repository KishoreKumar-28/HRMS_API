using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <summary>
    /// Provides operations for managing offboarding status and state history.
    /// </summary>
    public sealed class OffboardStateService : IOffboardStateService
    {
        private readonly IOffboardRepository _offboardRepository;
        private readonly IEmployeeOffboardStateHistoryRepository _stateHistoryRepository;

        public OffboardStateService(
            IOffboardRepository offboardRepository,
            IEmployeeOffboardStateHistoryRepository stateHistoryRepository)
        {
            _offboardRepository = offboardRepository ?? throw new ArgumentNullException(nameof(offboardRepository));
            _stateHistoryRepository = stateHistoryRepository ?? throw new ArgumentNullException(nameof(stateHistoryRepository));
        }

        public async Task<EmployeeOffboardDto?> SetOffboardingStatusAsync(long offboardId, string? newStatus, int changedBy, string title, string description)
        {
            if (offboardId <= 0) return null;

            var existing = await _offboardRepository.GetByIdAsync(offboardId);
            if (existing == null || existing.OffboardId == 0)
                return null;

            var oldStatus = existing.OffboardingStatus;
            existing.OffboardingStatus = newStatus ?? string.Empty;
            existing.EditedBy = changedBy;
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _offboardRepository.UpdateEmployeeOffboardAsync(existing);

            try
            {
                await TryCreateHistoryAsync(offboardId, oldStatus, newStatus, changedBy, title, description);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[OFFBOARD][StateService] Non-blocking history creation failed for OffboardId={offboardId}", ex);
            }

            return updated;
        }

        public async Task TryCreateHistoryAsync(long offboardId, string? fromStatus, string? toStatus, int changedBy, string title, string description)
        {
            try
            {
                if (offboardId <= 0) return;

                var dto = new EmployeeOffboardStateHistoryDto
                {
                    OffboardId = offboardId,
                    FromStatus = fromStatus ?? string.Empty,
                    ToStatus = toStatus ?? string.Empty,
                    Remarks = description,
                    ChangedBy = changedBy.ToString(),
                    ChangedAt = DateTime.UtcNow,
                    Title = title,
                    Description = description
                };

                await _stateHistoryRepository.CreateAsync(dto);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[OFFBOARD][StateService] Non-blocking history creation failed for OffboardId={offboardId}", ex);
            }
        }
    }
}
