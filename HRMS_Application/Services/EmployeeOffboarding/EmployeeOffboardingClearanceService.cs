using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <inheritdoc />
    public class EmployeeOffboardingClearanceService : IEmployeeOffboardingClearanceService
    {
        private readonly IEmployeeOffboardingClearanceRepository _repo;
        private readonly IOffboardRepository _offboardRepo;
		private readonly IEmployeeOffboardingChecklistRepository _checklistRepo;
		private readonly HRMSDbContext _context;

		public EmployeeOffboardingClearanceService(
			IEmployeeOffboardingClearanceRepository repo,
			IOffboardRepository offboardRepo,
			IEmployeeOffboardingChecklistRepository checklistRepo,
			HRMSDbContext context)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _offboardRepo = offboardRepo ?? throw new ArgumentNullException(nameof(offboardRepo));
			_checklistRepo = checklistRepo ?? throw new ArgumentNullException(nameof(checklistRepo));
			_context = context ?? throw new ArgumentNullException(nameof(context));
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
			if (offboardId <= 0)
				throw new ArgumentException("offboardId is required", nameof(offboardId));

			if (createdBy <= 0)
				throw new ArgumentException("createdBy is required", nameof(createdBy));

			var offboard = await _offboardRepo.GetByIdAsync(offboardId);
			if (offboard.OffboardId == 0)
				throw new KeyNotFoundException($"Offboard record not found. offboardId={offboardId}");

			var existing = (await _repo.GetAllAsync(offboardId)).ToList();

			if (clearanceTypeId.HasValue)
			{
				if (clearanceTypeId.Value <= 0)
					throw new ArgumentException("clearanceTypeId must be > 0 when provided", nameof(clearanceTypeId));

				var found = existing.FirstOrDefault(c => c.ClearanceTypeId == clearanceTypeId.Value);
				if (found != null && found.EmployeeClearanceId != 0)
				{
					await EnsureChecklistFromTemplatesAsync(found.EmployeeClearanceId, clearanceTypeId.Value, found.CompanyId, createdBy);
					return new[] { found };
				}

				var created = await _repo.CreateAsync(new EmployeeOffboardingClearanceDto
				{
					OffboardId = offboardId,
					ClearanceTypeId = clearanceTypeId.Value,
					Status = OffboardConstants.ClearanceStatusOpen,
					IsActive = true,
					CreatedBy = createdBy
				});

				if (created.EmployeeClearanceId != 0)
					await EnsureChecklistFromTemplatesAsync(created.EmployeeClearanceId, clearanceTypeId.Value, created.CompanyId, createdBy);

				return new[] { created };
			}

			// clearanceTypeId not provided => create for all available clearance types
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

			if (typeIds.Count == 0)
				throw new InvalidOperationException($"No active clearance types found for offboardId={offboardId}.");

			var results = new List<EmployeeOffboardingClearanceDto>();
			foreach (var typeId in typeIds)
			{
				var already = existing.FirstOrDefault(c => c.ClearanceTypeId == typeId);
				if (already != null && already.EmployeeClearanceId != 0)
				{
					await EnsureChecklistFromTemplatesAsync(already.EmployeeClearanceId, typeId, already.CompanyId, createdBy);
					results.Add(already);
					continue;
				}

				var created = await _repo.CreateAsync(new EmployeeOffboardingClearanceDto
				{
					OffboardId = offboardId,
					ClearanceTypeId = typeId,
					Status = OffboardConstants.ClearanceStatusOpen,
					IsActive = true,
					CreatedBy = createdBy
				});

				if (created.EmployeeClearanceId != 0)
					await EnsureChecklistFromTemplatesAsync(created.EmployeeClearanceId, typeId, created.CompanyId, createdBy);

				results.Add(created);
			}

			if (results.Count == 0)
				throw new InvalidOperationException($"Unable to initiate offboarding clearance for offboardId={offboardId}.");

			return results;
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
