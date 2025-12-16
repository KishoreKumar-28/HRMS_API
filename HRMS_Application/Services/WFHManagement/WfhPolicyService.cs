using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Application.Services.WFHManagement
{
    /// <inheritdoc />
    public class WfhPolicyService : IWfhPolicyService
    {
        private readonly IWfhPolicyRepository _repository;
        private readonly IEmployeeGradeService _employeeGradeService;
        private readonly ICompanyService _companyService;

        public WfhPolicyService(IWfhPolicyRepository repository, IEmployeeGradeService employeeGradeService, ICompanyService companyService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _employeeGradeService = employeeGradeService ?? throw new ArgumentNullException(nameof(employeeGradeService));
            _companyService = companyService ?? throw new ArgumentNullException(nameof(companyService));
        }

        /// <inheritdoc />
        public async Task<WfhPolicyDto> CreateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto)
        {
            AppLogger.Info($"CreateWfhPolicyAsync started for CompanyId: {wfhPolicyDto?.CompanyId}, GradeId: {wfhPolicyDto?.GradeId}");

            ArgumentNullException.ThrowIfNull(wfhPolicyDto, nameof(wfhPolicyDto));

            if (wfhPolicyDto.CompanyId == Guid.Empty)
                throw new ArgumentException("Valid CompanyId is required.", nameof(wfhPolicyDto.CompanyId));

            // Validate company exists
            var companies = await _companyService.GetCompanies(wfhPolicyDto.CompanyId);
            var company = companies?.Items.FirstOrDefault(c => c.CompanyId == wfhPolicyDto.CompanyId);
            if (company == null)
                throw new KeyNotFoundException("The specified company does not exist.");

            // Validate employee grade exists
            var gradeId = wfhPolicyDto.GradeId;
            var existingGrade = await _employeeGradeService.GetEmployeeGradeAsync(gradeId);
            if (existingGrade == null)
                throw new KeyNotFoundException("The specified employee grade does not exist.");

            // Validate employee grade is active
            if (!existingGrade.IsActive)
                throw new ArgumentException("Employee Grade is inactive and cannot be assigned to a policy.");

            // Validate effective dates
            var nowDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var effectiveFrom = wfhPolicyDto.EffectiveFrom;
            var effectiveTo = wfhPolicyDto.EffectiveTo ?? DateOnly.MaxValue;

            if (wfhPolicyDto.EffectiveTo.HasValue && effectiveFrom > effectiveTo)
                throw new ArgumentException("EffectiveFrom must be on or before EffectiveTo.", nameof(wfhPolicyDto.EffectiveFrom));

            // Do not allow EffectiveFrom in the past for new policy
            if (effectiveFrom < nowDate)
                throw new ArgumentException("EffectiveFrom cannot be in the past for a new policy.", nameof(wfhPolicyDto.EffectiveFrom));

            // Do not allow EffectiveTo in the past
            if (wfhPolicyDto.EffectiveTo.HasValue && effectiveTo < nowDate)
                throw new ArgumentException("EffectiveTo cannot be in the past.", nameof(wfhPolicyDto.EffectiveTo));

            // Fetch existing policies for same company & grade to validate overlaps and duplicates
            var existingPolicies = (await _repository.GetWfhPolicyAsync(wfhPolicyDto.CompanyId, gradeId))
                                    .Where(p => p.IsActive)
                                    .ToList();

            // Check duplicate policy name within same company
            if (existingPolicies.Any(p => string.Equals(p.WfhPolicyName, wfhPolicyDto.WfhPolicyName, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("A policy with the same name already exists for this company.");

            // Check overlapping policies
            foreach (var existing in existingPolicies)
            {
                var existingFrom = existing.EffectiveFrom;
                var existingTo = existing.EffectiveTo ?? DateOnly.MaxValue;

                // If intervals overlap -> invalid
                bool overlaps = effectiveFrom <= existingTo && existingFrom <= effectiveTo;
                if (overlaps)
                {
                    throw new InvalidOperationException("The specified effective period overlaps with an existing policy for the same grade.");
                }
            }

            // Ensure new EffectiveFrom is after the last policy's EffectiveFrom (if any)
            if (existingPolicies.Any())
            {
                var latestStart = existingPolicies.Max(p => p.EffectiveFrom);
                if (effectiveFrom <= latestStart)
                {
                    throw new ArgumentException("EffectiveFrom must be later than the most recent policy's EffectiveFrom.", nameof(wfhPolicyDto.EffectiveFrom));
                }
            }

            // Validate MaxWfhPerMonth and MaxWfhPerYear
            if (wfhPolicyDto.MaxWfhPerMonth == null && wfhPolicyDto.MaxWfhPerYear == null)
                throw new ArgumentException("MaxWfhPerMonth or MaxWfhPerYear is required.", nameof(wfhPolicyDto.MaxWfhPerMonth));

            // All validations passed - create
            var createdEntity = await _repository.CreateWfhPolicyAsync(wfhPolicyDto);
            AppLogger.Info($"CreateWfhPolicyAsync completed. PolicyId: {createdEntity?.WfhPolicyId}");
            return createdEntity;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteWfhPolicyAsync(long wfhPolicyId, int deletedBy)
        {
            AppLogger.Info($"DeleteWfhPolicyAsync started for PolicyId: {wfhPolicyId}, DeletedBy: {deletedBy}");

            // Ensure policy exists
            var wfhPolicy = await _repository.GetWfhPolicyByIdAsync(wfhPolicyId);
            if (wfhPolicy == null || wfhPolicy.WfhPolicyId == 0 || !wfhPolicy.IsActive)
            {
                AppLogger.Warn($"DeleteWfhPolicyAsync: PolicyId {wfhPolicyId} not found.");
                throw new KeyNotFoundException("Work from home policy not found and cannot be deleted.");
            }

            // Check if policy is in use
            var inUse = await _repository.IsWfhPolicyInUseAsync(wfhPolicyId);
            if (inUse)
            {
                AppLogger.Warn($"DeleteWfhPolicyAsync: PolicyId {wfhPolicyId} is in use and cannot be deleted.");
                throw new InvalidOperationException("The WFH policy is currently in use and cannot be deleted.");
            }

            var result = await _repository.DeleteWfhPolicyAsync(wfhPolicyId, deletedBy);
            AppLogger.Info($"DeleteWfhPolicyAsync completed for PolicyId: {wfhPolicyId}, Success: {result}");
            return result;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WfhPolicyDto>> GetAllWfhPolicyAsync()
        {
            var wfhPolicies = await _repository.GetAllWfhPolicyAsync();
            return wfhPolicies.Where(p => p.IsActive);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WfhPolicyDto>> GetWfhPolicyAsync(Guid? companyId = null, long? employeeGradeId = null)
        {
            var wfhPolicies = await _repository.GetWfhPolicyAsync(companyId, employeeGradeId);
            return wfhPolicies.Where(p => p.IsActive);
        }

        /// <inheritdoc />
        public async Task<WfhPolicyDto> GetWfhPolicyByIdAsync(long wfhPolicyId)
        {
            var wfhPolicy = await _repository.GetWfhPolicyByIdAsync(wfhPolicyId);
            if (wfhPolicy.WfhPolicyId <= 0)
                throw new KeyNotFoundException("WFH Policy not found.");
            return wfhPolicy;
        }

        /// <inheritdoc />
        public async Task<WfhPolicyDto> UpdateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto)
        {
            AppLogger.Info($"UpdateWfhPolicyAsync started for PolicyId: {wfhPolicyDto?.WfhPolicyId}, CompanyId: {wfhPolicyDto?.CompanyId}, GradeId: {wfhPolicyDto?.GradeId}");

            ArgumentNullException.ThrowIfNull(wfhPolicyDto, nameof(wfhPolicyDto));

            // Ensure policy exists
            var wfhPolicy = await _repository.GetWfhPolicyByIdAsync(wfhPolicyDto.WfhPolicyId);
            if (wfhPolicy == null || wfhPolicy.WfhPolicyId == 0 || !wfhPolicy.IsActive)
            {
                AppLogger.Warn($"UpdateWfhPolicyAsync: PolicyId {wfhPolicyDto.WfhPolicyId} not found.");
                throw new KeyNotFoundException("Work from home policy not found and cannot be updated.");
            }

            if (wfhPolicyDto.CompanyId == Guid.Empty)
                throw new ArgumentException("Valid CompanyId is required.");

            // Validate company exists
            var companies = await _companyService.GetCompanies(wfhPolicyDto.CompanyId);
            var company = companies?.Items.FirstOrDefault(c => c.CompanyId == wfhPolicyDto.CompanyId);
            if (company == null)
                throw new KeyNotFoundException("The specified company does not exist.");

            // Validate employee grade exists
            var gradeId = wfhPolicyDto.GradeId;
            var existingGrade = await _employeeGradeService.GetEmployeeGradeAsync(gradeId);
            if (existingGrade == null)
                throw new KeyNotFoundException("The specified employee grade does not exist.");

            // Validate employee grade is active
            if (!existingGrade.IsActive)
                throw new ArgumentException("Employee Grade is inactive and cannot be assigned to a policy.");

            // Validate effective dates
            var nowDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var effectiveFrom = wfhPolicyDto.EffectiveFrom;
            var effectiveTo = wfhPolicyDto.EffectiveTo ?? DateOnly.MaxValue;

            if (wfhPolicyDto.EffectiveTo.HasValue && effectiveFrom > effectiveTo)
                throw new ArgumentException("EffectiveFrom must be on or before EffectiveTo.");

            // Fetch existing policies for same company & grade to validate overlaps and duplicates. Exclude current policy.
            var existingPolicies = (await _repository.GetWfhPolicyAsync(wfhPolicyDto.CompanyId, gradeId))
                                    .Where(p => p.WfhPolicyId != wfhPolicyDto.WfhPolicyId && p.IsActive)
                                    .ToList();

            // Check duplicate policy name within same company (excluding current)
            if (existingPolicies.Any(p => string.Equals(p.WfhPolicyName, wfhPolicyDto.WfhPolicyName, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("A policy with the same name already exists for this company.");

            // Check overlapping policies (excluding current)
            foreach (var existing in existingPolicies)
            {
                var existingFrom = existing.EffectiveFrom;
                var existingTo = existing.EffectiveTo ?? DateOnly.MaxValue;

                bool overlaps = effectiveFrom <= existingTo && existingFrom <= effectiveTo;
                if (overlaps)
                {
                    throw new InvalidOperationException("The specified effective period overlaps with an existing policy for the same grade.");
                }
            }

            // Ensure new EffectiveFrom is after the last policy's EffectiveFrom (if any)
            if (existingPolicies.Any())
            {
                var latestStart = existingPolicies.Max(p => p.EffectiveFrom);
                if (effectiveFrom <= latestStart)
                {
                    throw new ArgumentException("EffectiveFrom must be later than the most recent policy's EffectiveFrom.");
                }
            }

            // All validations passed - update
            var updatedEntity = await _repository.UpdateWfhPolicyAsync(wfhPolicyDto);
            AppLogger.Info($"UpdateWfhPolicyAsync completed. PolicyId: {updatedEntity?.WfhPolicyId}");
            return updatedEntity;
        }
    }
}
