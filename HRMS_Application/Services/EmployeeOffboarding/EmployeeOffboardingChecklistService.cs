using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <inheritdoc />
    public sealed class EmployeeOffboardingChecklistService : IEmployeeOffboardingChecklistService
    {
        private readonly IEmployeeOffboardingChecklistRepository _checklistRepo;
        private readonly IEmployeeOffboardingClearanceRepository _clearanceRepo;
        private readonly IOffboardStateService _offboardStateService;
        private readonly IOffboardingEmailService _offboardingEmailService;

        public EmployeeOffboardingChecklistService(
            IEmployeeOffboardingChecklistRepository checklistRepo,
            IEmployeeOffboardingClearanceRepository clearanceRepo,
            IOffboardStateService offboardStateService,
            IOffboardingEmailService offboardingEmailService)
        {
            _checklistRepo = checklistRepo ?? throw new ArgumentNullException(nameof(checklistRepo));
            _clearanceRepo = clearanceRepo ?? throw new ArgumentNullException(nameof(clearanceRepo));
            _offboardStateService = offboardStateService ?? throw new ArgumentNullException(nameof(offboardStateService));
            _offboardingEmailService = offboardingEmailService ?? throw new ArgumentNullException(nameof(offboardingEmailService));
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

            if (dto.EmployeeClearanceId <= 0)
                return new();

            var updated = await _checklistRepo.UpdateAsync(dto);

            await TryUpdateClearanceCompletionStatusAsync(updated.EmployeeClearanceId, updatedBy);

            return updated;
        }

        public async Task<IEnumerable<EmployeeOffboardingChecklistDto>> SaveChecklistResponsesAsync(
            SaveOffboardingChecklistResponsesRequestDto request,
            int updatedBy)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (request.Items is null || request.Items.Count == 0)
                throw new ArgumentException("items is required", nameof(request));

            var hasClearanceScope = request.EmployeeClearanceId.GetValueOrDefault() > 0;
            var hasOffboardScope = request.OffboardId.GetValueOrDefault() > 0;

            if (!hasClearanceScope && !hasOffboardScope)
                throw new ArgumentException("employeeClearanceId or offboardId is required", nameof(request));

            if (hasClearanceScope && hasOffboardScope)
                throw new ArgumentException("Provide either employeeClearanceId or offboardId (not both)", nameof(request));

            // Required fields for each item
            if (request.Items.Any(i => i is null || i.ChecklistId <= 0))
                throw new ArgumentException("each item must include a valid checklistId", nameof(request));

            if (request.Items.Any(i => i.IsChecked is null))
                throw new ArgumentException("isChecked is required for each item", nameof(request));

            var results = new List<EmployeeOffboardingChecklistDto>(request.Items.Count);
            var affectedClearanceIds = new HashSet<long>();

            foreach (var item in request.Items)
            {
                var scopedItem = new SaveOffboardingChecklistResponseRequestDto
                {
                    OffboardId = request.OffboardId,
                    EmployeeClearanceId = request.EmployeeClearanceId,
                    ChecklistId = item.ChecklistId,
                    IsChecked = item.IsChecked,
                    IsActive = item.IsActive
                };

                var updatedItem = await SaveChecklistResponseAsync(scopedItem, updatedBy);
                if (updatedItem.ChecklistId == 0)
                    throw new InvalidOperationException($"Unable to save checklist response. checklistId={item.ChecklistId}");

                results.Add(updatedItem);
                if (updatedItem.EmployeeClearanceId > 0)
                    affectedClearanceIds.Add(updatedItem.EmployeeClearanceId);
            }

            foreach (var clearanceId in affectedClearanceIds)
            {
                await TryUpdateClearanceCompletionStatusAsync(clearanceId, updatedBy);
            }

            return results;
        }

        private async Task TryUpdateClearanceCompletionStatusAsync(long employeeClearanceId, int updatedBy)
        {
            if (employeeClearanceId <= 0)
                return;

            var items = await _checklistRepo.GetAllAsync(employeeClearanceId);
            var allChecked = AreAllActiveChecklistItemsChecked(items);

            var clearance = await _clearanceRepo.GetByIdAsync(employeeClearanceId);
            if (clearance.EmployeeClearanceId == 0)
                return;

            if (allChecked)
            {
                await MarkClearanceCompletedAsync(clearance, updatedBy);
                return;
            }

            await MarkClearanceOpenAsync(clearance, updatedBy);
        }

        private static bool AreAllActiveChecklistItemsChecked(IEnumerable<EmployeeOffboardingChecklistDto> items)
        {
            var activeItems = items.Where(i => i.IsActive).ToList();
            return activeItems.Count > 0 && activeItems.All(i => i.IsChecked == true);
        }

        private async Task MarkClearanceCompletedAsync(EmployeeOffboardingClearanceDto clearance, int updatedBy)
        {
            if (string.Equals(clearance.Status, OffboardConstants.ClearanceStatusCompleted, StringComparison.OrdinalIgnoreCase)
                && clearance.CompletedAt is not null
                && clearance.CompletedBy is not null)
                return;

            clearance.Status = OffboardConstants.ClearanceStatusCompleted;
            clearance.CompletedAt = DateTime.UtcNow;
            clearance.CompletedBy = updatedBy;
            clearance.EditedBy = updatedBy;
            clearance.UpdatedAt = DateTime.UtcNow;
            await _clearanceRepo.UpdateAsync(clearance);

            // Update offboard status to ClearanceDone and record history (non-blocking)
            try
            {
                await _offboardStateService.SetOffboardingStatusAsync(clearance.OffboardId, OffboardConstants.StateClearanceDone, updatedBy, "Clearance Completed", "All clearances completed");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[CHECKLIST] Failed to set offboard status to ClearanceDone for OffboardId={clearance.OffboardId}", ex);
            }

            // Trigger exit interview invitation to the employee (non-blocking)
            try
            {
                await _offboardingEmailService.SendExitInterviewInvitationAsync(clearance.OffboardId, updatedBy);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[CHECKLIST] Failed to send exit interview invitation for OffboardId={clearance.OffboardId}", ex);
            }
        }

        private async Task MarkClearanceOpenAsync(EmployeeOffboardingClearanceDto clearance, int updatedBy)
        {
            if (string.Equals(clearance.Status, OffboardConstants.ClearanceStatusOpen, StringComparison.OrdinalIgnoreCase)
                && clearance.CompletedAt is null
                && clearance.CompletedBy is null)
                return;

            clearance.Status = OffboardConstants.ClearanceStatusOpen;
            clearance.CompletedAt = null;
            clearance.CompletedBy = null;
            clearance.EditedBy = updatedBy;
            clearance.UpdatedAt = DateTime.UtcNow;
            await _clearanceRepo.UpdateAsync(clearance);

            // Ensure offboard status is at least ClearancePending
            try
            {
                await _offboardStateService.SetOffboardingStatusAsync(clearance.OffboardId, OffboardConstants.StateClearancePending, updatedBy, "Clearance Opened", "Clearance reopened");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[CHECKLIST] Failed to set offboard status to ClearancePending for OffboardId={clearance.OffboardId}", ex);
            }
        }
    }
}
