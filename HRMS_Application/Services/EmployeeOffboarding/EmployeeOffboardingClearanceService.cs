using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <inheritdoc />
    /// <summary>
    /// Provides operations for managing employee offboarding clearance and checklist.
    /// </summary>
    public class EmployeeOffboardingClearanceService : IEmployeeOffboardingClearanceService
    {
        private readonly IEmployeeOffboardingClearanceRepository _repo;
        private readonly IOffboardRepository _offboardRepo;
		private readonly IEmployeeOffboardingChecklistRepository _checklistRepo;
		private readonly HRMSDbContext _context;
        private readonly IOffboardStateService _offboardStateService;

		public EmployeeOffboardingClearanceService(
			IEmployeeOffboardingClearanceRepository repo,
			IOffboardRepository offboardRepo,
			IEmployeeOffboardingChecklistRepository checklistRepo,
			HRMSDbContext context,
			IOffboardStateService offboardStateService)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _offboardRepo = offboardRepo ?? throw new ArgumentNullException(nameof(offboardRepo));
			_checklistRepo = checklistRepo ?? throw new ArgumentNullException(nameof(checklistRepo));
			_context = context ?? throw new ArgumentNullException(nameof(context));
            _offboardStateService = offboardStateService ?? throw new ArgumentNullException(nameof(offboardStateService));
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

		public async Task<IEnumerable<EmployeeOffboardingClearanceDto>> InitiateOffboardingClearanceAsync(long offboardId, int? clearanceTypeId, int createdBy)
        {
			AppLogger.Info($"Initiating offboarding clearance. offboardId={offboardId}, clearanceTypeId={clearanceTypeId}, createdBy={createdBy}");

			if (offboardId <= 0)
			{
				AppLogger.Warn($"Invalid offboardId. offboardId={offboardId}");
				throw new ArgumentException("Invalid offboarding request.", nameof(offboardId));
			}

			if (createdBy <= 0)
			{
				AppLogger.Warn($"Invalid createdBy. createdBy={createdBy}, offboardId={offboardId}");
				throw new ArgumentException("Invalid offboarding request.", nameof(createdBy));
			}

			var offboard = await _offboardRepo.GetByIdAsync(offboardId);
			if (offboard.OffboardId == 0)
			{
				AppLogger.Warn($"Offboard record not found. offboardId={offboardId}");
				throw new KeyNotFoundException("Offboarding record not found.");
			}

			// Ensure offboard is in a state that allows clearance initiation
			if (!IsOffboardingApproved(offboard.OffboardingStatus))
			{
				AppLogger.Warn($"Offboarding is not approved. offboardId={offboardId}, status={offboard.OffboardingStatus}");
				throw new InvalidOperationException("Offboarding is not approved for clearance initiation.");
			}

			var existing = (await _repo.GetAllAsync(offboardId)).ToList();

			if (clearanceTypeId.HasValue)
			{
				if (clearanceTypeId.Value <= 0)
				{
					AppLogger.Warn($"Invalid clearanceTypeId. offboardId={offboardId}, clearanceTypeId={clearanceTypeId}");
					throw new ArgumentException("Invalid offboarding request.", nameof(clearanceTypeId));
				}

				var found = existing.FirstOrDefault(c => c.ClearanceTypeId == clearanceTypeId.Value);
				if (found != null && found.EmployeeClearanceId != 0)
				{
					AppLogger.Info($"Clearance already exists. offboardId={offboardId}, clearanceTypeId={clearanceTypeId.Value}, employeeClearanceId={found.EmployeeClearanceId}");
					await EnsureChecklistFromTemplatesAsync(found.EmployeeClearanceId, clearanceTypeId.Value, found.CompanyId, createdBy);
					return new[] { found };
				}

				AppLogger.Info($"Creating clearance. offboardId={offboardId}, clearanceTypeId={clearanceTypeId.Value}");
				var created = await _repo.CreateAsync(new EmployeeOffboardingClearanceDto
				{
					OffboardId = offboardId,
					ClearanceTypeId = clearanceTypeId.Value,
					Status = OffboardConstants.ClearanceStatusOpen,
					IsActive = true,
					CreatedBy = createdBy
				});

				if (created.EmployeeClearanceId != 0)
				{
					AppLogger.Info($"Created clearance. offboardId={offboardId}, clearanceTypeId={clearanceTypeId.Value}, employeeClearanceId={created.EmployeeClearanceId}");
					await EnsureChecklistFromTemplatesAsync(created.EmployeeClearanceId, clearanceTypeId.Value, created.CompanyId, createdBy);
                }

				return new[] { created };
			}

			// If ClearanceTypeId is not provided - Create for all available clearance types
			var typesQuery = _context.ClearanceTypes
				.AsNoTracking()
				.Where(t => t.IsActive);

			if (offboard.CompanyId != Guid.Empty)
			{
				typesQuery = typesQuery.Where(t => t.CompanyId == null || t.CompanyId == offboard.CompanyId);
			}
			else
			{
				typesQuery = typesQuery.Where(t => t.CompanyId == null);
			}

			var typeIds = await typesQuery
				.Select(t => t.ClearanceTypeId)
				.Distinct()
				.ToListAsync();

			AppLogger.Info($"Initiating bulk clearance creation. offboardId={offboardId}, clearanceTypeCount={typeIds.Count}");

			if (typeIds.Count == 0)
			{
				AppLogger.Warn($"No active clearance types found. offboardId={offboardId}");
				throw new InvalidOperationException("No active clearance types found.");
			}

			var results = new List<EmployeeOffboardingClearanceDto>();
			foreach (var typeId in typeIds)
			{
				var already = existing.FirstOrDefault(c => c.ClearanceTypeId == typeId);
				if (already != null && already.EmployeeClearanceId != 0)
				{
					AppLogger.Debug($"Clearance already exists (bulk). offboardId={offboardId}, clearanceTypeId={typeId}, employeeClearanceId={already.EmployeeClearanceId}");
					await EnsureChecklistFromTemplatesAsync(already.EmployeeClearanceId, typeId, already.CompanyId, createdBy);
					results.Add(already);
					continue;
				}

				AppLogger.Debug($"Creating clearance (bulk). offboardId={offboardId}, clearanceTypeId={typeId}");
				var created = await _repo.CreateAsync(new EmployeeOffboardingClearanceDto
				{
					OffboardId = offboardId,
					ClearanceTypeId = typeId,
					Status = OffboardConstants.ClearanceStatusOpen,
					IsActive = true,
					CreatedBy = createdBy
				});

				if (created.EmployeeClearanceId != 0)
				{
					AppLogger.Debug($"Created clearance (bulk). offboardId={offboardId}, clearanceTypeId={typeId}, employeeClearanceId={created.EmployeeClearanceId}");
					await EnsureChecklistFromTemplatesAsync(created.EmployeeClearanceId, typeId, created.CompanyId, createdBy);
				}

				results.Add(created);
			}

			if (results.Count == 0)
			{
				AppLogger.Error($"Unable to initiate offboarding clearance. offboardId={offboardId}");
				throw new InvalidOperationException("Unable to initiate offboarding clearance.");
			}

			AppLogger.Info($"Offboarding clearance initiation completed. offboardId={offboardId}, resultCount={results.Count}");

            // Ensure offboarding status reflects that clearance has begun
            try
            {
                await _offboardStateService.SetOffboardingStatusAsync(offboardId, OffboardConstants.StateClearancePending, createdBy, "Clearance Initiated", "Offboarding clearance initiated");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[CLEARANCE] Failed to set offboard status to ClearancePending for OffboardId={offboardId}", ex);
            }

            return results;
        }

		private static bool IsOffboardingApproved(string? status)
		{
			if (string.IsNullOrWhiteSpace(status))
				return false;

			return status.Trim().Equals(OffboardConstants.StateApproved, StringComparison.OrdinalIgnoreCase)
				|| status.Trim().Equals(OffboardConstants.StateClearancePending, StringComparison.OrdinalIgnoreCase)
				|| status.Trim().Equals(OffboardConstants.StateExitInterviewDone, StringComparison.OrdinalIgnoreCase)
				|| status.Trim().Equals(OffboardConstants.StateCompleted, StringComparison.OrdinalIgnoreCase);
		}

		private async Task EnsureChecklistFromTemplatesAsync(
			long employeeClearanceId,
			int clearanceTypeId,
			Guid? companyId,
			int createdBy)
		{
			if (employeeClearanceId <= 0 || clearanceTypeId <= 0)
				return;

			var existing = await _checklistRepo.GetAllAsync(employeeClearanceId);
			var existingLabels = new HashSet<string>(
				existing
					.Where(i => !string.IsNullOrWhiteSpace(i.ItemLabel))
					.Select(i => i.ItemLabel.Trim()),
				StringComparer.OrdinalIgnoreCase);

			var templateQuery = _context.OffboardingChecklistTemplates
				.AsNoTracking()
				.Where(t => t.IsActive && t.ClearanceTypeId == clearanceTypeId);

			// Prefer templates scoped to company when companyId is known, otherwise include global (CompanyId == null)
			if (companyId.HasValue && companyId.Value != Guid.Empty)
			{
				templateQuery = templateQuery.Where(t => t.CompanyId == null || t.CompanyId == companyId.Value);
			}
			else
			{
				templateQuery = templateQuery.Where(t => t.CompanyId == null);
			}

			var templates = await templateQuery
				.OrderBy(t => t.DisplayOrder)
				.ThenBy(t => t.TemplateId)
				.ToListAsync();

			foreach (var template in templates)
			{
				var itemLabel = template.ItemLabel?.Trim();
				if (string.IsNullOrWhiteSpace(itemLabel))
					continue;

				if (existingLabels.Contains(itemLabel))
					continue;

				await _checklistRepo.CreateAsync(new EmployeeOffboardingChecklistDto
				{
					EmployeeClearanceId = employeeClearanceId,
					ItemLabel = itemLabel,
					IsChecked = false,
					UpdatedBy = createdBy,
					UpdatedAt = DateTime.UtcNow,
					IsActive = true
				});
			}
		}
    }
}
