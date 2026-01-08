using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.Data;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
    public class LeavePolicyService : ILeavePolicyService
    {
        private readonly ILeavePolicyRepository _repository;
        private readonly HRMSDbContext _context;
        private readonly IMaritalStatusMasterService _maritalStatusMasterService;
        private readonly CurrentUserAccessor _user;
        private readonly IEmployeeGradeService _employeeGradeService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly IEmployeeTypeService _employeeTypeService;

        public LeavePolicyService(ILeavePolicyRepository repository, HRMSDbContext context, IMaritalStatusMasterService maritalStatusMasterService, CurrentUserAccessor user, IEmployeeGradeService employeeGradeService, ILeaveTypeService leaveTypeService, IEmployeeTypeService employeeTypeService)
        {
            _repository = repository;
            _context = context;
            _maritalStatusMasterService = maritalStatusMasterService;
            _user = user;
            _employeeGradeService = employeeGradeService ?? throw new ArgumentNullException(nameof(employeeGradeService));
            _leaveTypeService = leaveTypeService ?? throw new ArgumentNullException(nameof(leaveTypeService));
            _employeeTypeService = employeeTypeService ?? throw new ArgumentNullException(nameof(employeeTypeService));
        }

        /// <inheritdoc />
        public async Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            ArgumentNullException.ThrowIfNull(leavePolicyDto, nameof(leavePolicyDto));

            DataHelper.SanitizeLeavePolicyDto(leavePolicyDto);

            // Validation: Validate employee type and leave type exist in the system
            var empTypeExists = await _context.EmployeeTypes.FindAsync(leavePolicyDto.EmpTypeId) ?? throw new KeyNotFoundException("The specified employee type does not exist.");
            var leaveTypeExists = await _context.LeaveTypes.FindAsync(leavePolicyDto.LeaveTypeId);
            if (leaveTypeExists == null)
            {
                throw new KeyNotFoundException("The specified leave type does not exist.");
            }

            // Validate Leave Type is active
            var leaveType = await _leaveTypeService.GetLeaveTypeAsync(leavePolicyDto.LeaveTypeId);
            if (leaveType == null || !leaveType.IsActive)
            {
                throw new ArgumentException("Selected Leave Type is inactive and cannot be used.");
            }

            // Validate Employee Type is active
            var employeeType = await _employeeTypeService.GetEmployeeTypeAsync(leavePolicyDto.EmpTypeId);
            if (employeeType == null || !employeeType.IsActive)
            {
                throw new ArgumentException("Employee Type is inactive. Please select an active Employee Type.");
            }

            // Validation: Validate Company exists in the system
            var companyExists = await _context.Companies.FindAsync(leavePolicyDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");

            // Validate branch exists (if specified)
            if (leavePolicyDto.BranchId.HasValue)
            {
                var branchExists = await _context.Branches.FindAsync(leavePolicyDto.BranchId.Value) ?? throw new KeyNotFoundException($"The specified branch does not exist.");

                // Optional: Validate that branch belongs to the specified company
                if (branchExists.CompanyId != leavePolicyDto.CompanyId)
                {
                    throw new InvalidOperationException($"The {branchExists.BranchName} branch does not belong to the {companyExists.Name} company.");
                }
            }

            // Validation: Check for overlapping leave policies with proper null handling for EffectiveTo
            var existingPoliciesForValidation = await GetLeavePolicyAsync(leavePolicyDto.CompanyId, leavePolicyDto.BranchId, leavePolicyDto.EmpTypeId, leavePolicyDto.LeaveTypeId, leavePolicyDto.GradeId);
            var conflictingPolicies = existingPoliciesForValidation
                .Where(p => p.IsActive) // Only check active policies
                .Where(p =>
                {
                    var existingFrom = p.EffectiveFrom;
                    var existingTo = p.EffectiveTo ?? DateOnly.MaxValue; // Treat null as indefinite
                    var newFrom = leavePolicyDto.EffectiveFrom;
                    var newTo = leavePolicyDto.EffectiveTo ?? DateOnly.MaxValue;

                    // Check for date overlap: periods overlap if start1 <= end2 && start2 <= end1
                    return newFrom <= existingTo && existingFrom <= newTo;
                });

            if (conflictingPolicies.Any())
            {
                throw new InvalidOperationException($"An active leave policy already exists for the given employee type, employee grade and leave type with overlapping effective dates.");
            }

            // Validation: Check if the Marital Status exists (if specified)
            if (leavePolicyDto.MaritalStatusIds != null && leavePolicyDto.MaritalStatusIds.Count != 0)
            {
                var allMaritalStatuses = await _maritalStatusMasterService.GetAllMaritalStatusesAsync();
                var validIds = allMaritalStatuses.Select(ms => ms.MaritalStatusId).ToHashSet();
                var invalidIds = leavePolicyDto.MaritalStatusIds.Where(id => !validIds.Contains(id)).ToList();

                if (invalidIds.Count != 0)
                {
                    throw new KeyNotFoundException($"The specified marital statuses do not exist.");
                }
            }

            // Validation: If expiry type is 'Never', expiry period must be null
            if (leavePolicyDto.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
            {
                leavePolicyDto.ExpiryPeriod = null;
            }
            else
            {
                if (!leavePolicyDto.ExpiryPeriod.HasValue || leavePolicyDto.ExpiryPeriod.Value <= 0)
                {
                    throw new Exception("Leave policy expiry period must be greater than 0 when expiry type is 'In Days'");
                }
            }

            // Validation: If carry forward type is 'None', carry forward expiry must be null
            if (leavePolicyDto.CarryForwardType == LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_None))
            {
                leavePolicyDto.CarryForwardExpiry = null;
            }
            else
            {
                if (!leavePolicyDto.CarryForwardExpiry.HasValue || leavePolicyDto.CarryForwardExpiry.Value <= 0)
                {
                    throw new Exception("Carry forward expiry must be greater than zero when carry forward type is not 'None'");
                }

                if (leavePolicyDto.CarryForwardType != LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_None) && leavePolicyDto.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
                {
                    throw new InvalidOperationException("Carry forward is not allowed when leave expiry type is set to 'Never'. Please either disable carry forward or set an expiration policy for leaves.");
                }
            }

            // Validate employee grade exists
            if (!leavePolicyDto.GradeId.HasValue)
                throw new ArgumentException("GradeId is required.", nameof(leavePolicyDto.GradeId));

            var gradeIdInt = (int)leavePolicyDto.GradeId.Value;
            var existingGrade = await _employeeGradeService.GetEmployeeGradeAsync(gradeIdInt);
            if (existingGrade == null)
                throw new KeyNotFoundException("The specified employee grade does not exist.");

            // Validate employee grade is active
            if (!existingGrade.IsActive)
                throw new ArgumentException("Employee Grade is inactive and cannot be assigned to a policy.");

            // Validate effective dates
            var nowDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var effectiveFrom = leavePolicyDto.EffectiveFrom;
            var effectiveTo = leavePolicyDto.EffectiveTo;

            if (leavePolicyDto.EffectiveTo.HasValue && effectiveFrom > effectiveTo)
                throw new ArgumentException("EffectiveFrom must be on or before EffectiveTo.", nameof(leavePolicyDto.EffectiveFrom));

            // Do not allow EffectiveFrom in the past for new policy
            if (effectiveFrom < nowDate)
                throw new ArgumentException("EffectiveFrom cannot be in the past for a new policy.", nameof(leavePolicyDto.EffectiveFrom));

            // Do not allow EffectiveTo in the past
            if (leavePolicyDto.EffectiveTo.HasValue && effectiveTo < nowDate)
                throw new ArgumentException("EffectiveTo cannot be in the past.", nameof(leavePolicyDto.EffectiveTo));

            // If Monthly accrual is set, it cannot exceed the Yearly allocation
            if (leavePolicyDto.IsMonthlyCredit && leavePolicyDto.MonthlyCredit.HasValue)
            {
                if (leavePolicyDto.MonthlyCredit.Value * 12 > leavePolicyDto.YearlyLeaveLimit)
                {
                    throw new ArgumentException("Monthly accrual cannot exceed the yearly allocation.");
                }
            }

            var createdEntity = await _repository.CreateLeavePolicyAsync(leavePolicyDto);

            return createdEntity;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteLeavePolicyAsync(long leavePolicyId, int deletedBy)
        {
            AppLogger.Info($"DeleteLeavePolicyAsync started for PolicyId: {leavePolicyId}, DeletedBy: {deletedBy}");

            var policy = await _repository.GetLeavePolicyByIdAsync(leavePolicyId);
            if (policy == null || policy.LeavePolicyId == 0)
            {
                AppLogger.Warn($"DeleteLeavePolicyAsync: PolicyId {leavePolicyId} not found.");
                return false;
            }

            // Ensure policy exists
            var leavePolicy = await _repository.GetLeavePolicyByIdAsync(leavePolicyId);
            if (leavePolicy == null || leavePolicy.LeavePolicyId == 0 || !leavePolicy.IsActive)
            {
                AppLogger.Warn($"DeleteLeavePolicyAsync: PolicyId {leavePolicyId} not found.");
                throw new KeyNotFoundException("Leave policy not found and cannot be deleted.");
            }

            var inUse = await _repository.IsLeavePolicyInUseAsync(leavePolicyId);
            if (inUse)
            {
                AppLogger.Warn($"DeleteLeavePolicyAsync: PolicyId {leavePolicyId} is in use and cannot be deleted.");
                throw new InvalidOperationException("The leave policy is currently in use and cannot be deleted.");
            }

            var result = await _repository.DeleteLeavePolicyAsync(leavePolicyId, deletedBy);
            AppLogger.Info($"DeleteLeavePolicyAsync completed for PolicyId: {leavePolicyId}, Success: {result}");
            return result;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync()
        {
            // Get Current Logged in User ID
            int loggedInUserId = _user.UserIdInt();
            bool isSuperAdmin = _user.IsSuperAdmin();
            Guid loggedInUserCompanyId = _user.CompanyId();
            int loggedInUserBranchId = _user.BranchId();

            var leavePolicies = await _repository.GetAllLeavePolicyAsync();

            // Authorization: Check if the user is not super admin, then restrict companyId and branchId to logged in user's company and branch
            if (!isSuperAdmin)
            {
                leavePolicies = leavePolicies.Where(x => x.CompanyId == loggedInUserCompanyId && (x.BranchId == loggedInUserBranchId || !x.BranchId.HasValue));
            }

            return leavePolicies.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? leaveTypeId = null, long? gradeId = null)
        {
            // Get Current Logged in User ID
            int loggedInUserId = _user.UserIdInt();
            bool isSuperAdmin = _user.IsSuperAdmin();
            Guid loggedInUserCompanyId = _user.CompanyId();
            int loggedInUserBranchId = _user.BranchId();

            // Authorization: Check if the user is not super admin, then restrict companyId and branchId to logged in user's company and branch
            if (!isSuperAdmin)
            {
                companyId = loggedInUserCompanyId;
                branchId = loggedInUserBranchId;
            }

            var leavePolicies = await _repository.GetLeavePolicyAsync(companyId, branchId, empTypeId, leaveTypeId, gradeId);

            return leavePolicies.Where(x => x.IsActive).OrderByDescending(x => x.CreatedAt);
        }

        /// <inheritdoc />
        public async Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId)
        {
            // Get Current Logged in User ID
            bool isSuperAdmin = _user.IsSuperAdmin();
            Guid loggedInUserCompanyId = _user.CompanyId();
            int loggedInUserBranchId = _user.BranchId();

            var leavePolicy = await _repository.GetLeavePolicyByIdAsync(leavePolicyId);

            // Authorization: Ensure that non-super admin users can only access leave policies belonging to their company and branch
            if (!isSuperAdmin)
            {
                // Tolerate nulls for BranchId or CompanyId
                if (leavePolicy.CompanyId != loggedInUserCompanyId || (leavePolicy.BranchId.HasValue && leavePolicy.BranchId.Value != loggedInUserBranchId))
                {
                    leavePolicy = new LeavePolicyDto();
                }
            }

            if (leavePolicy.LeavePolicyId <= 0)
                throw new KeyNotFoundException("Leave policy not found.");

            return leavePolicy;
        }

        /// <inheritdoc />
        public async Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            ArgumentNullException.ThrowIfNull(leavePolicyDto, nameof(leavePolicyDto));

            DataHelper.SanitizeLeavePolicyDto(leavePolicyDto);

            // Ensure policy exists
            var leavePolicy = await _repository.GetLeavePolicyByIdAsync(leavePolicyDto.LeavePolicyId);
            if (leavePolicy == null || leavePolicy.LeavePolicyId == 0 || !leavePolicy.IsActive)
            {
                AppLogger.Warn($"UpdateLeavePolicyAsync: PolicyId {leavePolicyDto.LeavePolicyId} not found.");
                throw new KeyNotFoundException("Leave policy not found and cannot be updated.");
            }

            // Validation: Validate employee type and leave type exist in the system
            var empTypeExists = await _context.EmployeeTypes.FindAsync(leavePolicyDto.EmpTypeId) ?? throw new KeyNotFoundException("The specified employee type does not exist.");
            var leaveTypeExists = await _context.LeaveTypes.FindAsync(leavePolicyDto.LeaveTypeId) ?? throw new KeyNotFoundException("The specified leave type does not exist.");

            // Validate Leave Type is active
            var leaveTypeUpdate = await _leaveTypeService.GetLeaveTypeAsync(leavePolicyDto.LeaveTypeId);
            if (leaveTypeUpdate == null || !leaveTypeUpdate.IsActive)
            {
                throw new ArgumentException("Selected Leave Type is inactive and cannot be used.");
            }

            // Validate Employee Type is active
            var employeeTypeUpdate = await _employeeTypeService.GetEmployeeTypeAsync(leavePolicyDto.EmpTypeId);
            if (employeeTypeUpdate == null || !employeeTypeUpdate.IsActive)
            {
                throw new ArgumentException("Employee Type is inactive. Please select an active Employee Type.");
            }

            // Validation: Validate Company exists in the system
            var companyExists = await _context.Companies.FindAsync(leavePolicyDto.CompanyId) ?? throw new KeyNotFoundException("The specified company does not exist.");

            // Validate branch exists (if specified)
            if (leavePolicyDto.BranchId.HasValue)
            {
                var branchExists = await _context.Branches.FindAsync(leavePolicyDto.BranchId.Value) ?? throw new KeyNotFoundException($"The specified branch does not exist.");

                // Optional: Validate that branch belongs to the specified company
                if (branchExists.CompanyId != leavePolicyDto.CompanyId)
                {
                    throw new InvalidOperationException($"The {branchExists.BranchName} branch does not belong to the {companyExists.Name} company.");
                }
            }

            // Validation: Check if a leave policy already exists for the given employee type and leave type and employee grade with overlapping effective dates
            var existingPoliciesForValidation = await GetLeavePolicyAsync(leavePolicyDto.CompanyId, leavePolicyDto.BranchId, leavePolicyDto.EmpTypeId, leavePolicyDto.LeaveTypeId, leavePolicyDto.GradeId);
            var conflictingPolicies = existingPoliciesForValidation
                .Where(p => p.LeavePolicyId != leavePolicyDto.LeavePolicyId) // Exclude current policy
                .Where(p => p.IsActive) // Only check active policies
                .Where(p =>
                {
                    var existingFrom = p.EffectiveFrom;
                    var existingTo = p.EffectiveTo ?? DateOnly.MaxValue; // Treat null as indefinite
                    var newFrom = leavePolicyDto.EffectiveFrom;
                    var newTo = leavePolicyDto.EffectiveTo ?? DateOnly.MaxValue;

                    // Check for date overlap: periods overlap if start1 <= end2 && start2 <= end1
                    return newFrom <= existingTo && existingFrom <= newTo;
                });

            if (conflictingPolicies.Any())
            {
                throw new InvalidOperationException($"An active leave policy already exists for the given employee type, employee grade and leave type with overlapping effective dates.");
            }

            // Validation: Check if the Marital Status exists (if specified)
            if (leavePolicyDto.MaritalStatusIds != null && leavePolicyDto.MaritalStatusIds.Count != 0)
            {
                var allMaritalStatuses = await _maritalStatusMasterService.GetAllMaritalStatusesAsync();
                var validIds = allMaritalStatuses.Select(ms => ms.MaritalStatusId).ToHashSet();
                var invalidIds = leavePolicyDto.MaritalStatusIds.Where(id => !validIds.Contains(id)).ToList();

                if (invalidIds.Count != 0)
                {
                    throw new KeyNotFoundException($"The specified marital statuses do not exist.");
                }
            }

            // Validation: If expiry type is 'Never', expiry period must be null
            if (leavePolicyDto.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
            {
                leavePolicyDto.ExpiryPeriod = null;
            }
            else
            {
                if (!leavePolicyDto.ExpiryPeriod.HasValue || leavePolicyDto.ExpiryPeriod.Value <= 0)
                {
                    throw new Exception("Leave policy expiry period must be greater than zero when expiry type is 'In Days'");
                }
            }

            // Validation: If carry forward type is 'None', carry forward expiry must be null
            if (leavePolicyDto.CarryForwardType == LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_None))
            {
                leavePolicyDto.CarryForwardExpiry = null;
            }
            else
            {
                if (!leavePolicyDto.CarryForwardExpiry.HasValue || leavePolicyDto.CarryForwardExpiry.Value <= 0)
                {
                    throw new Exception("Carry forward expiry must be greater than zeros when carry forward type is not 'None'");
                }

                if (leavePolicyDto.CarryForwardType != LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_None) && leavePolicyDto.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
                {
                    throw new InvalidOperationException("Carry forward is not allowed when leave expiry type is set to 'Never'. Please either disable carry forward or set an expiration policy for leaves.");
                }
            }

            // Validate employee grade exists
            if (!leavePolicyDto.GradeId.HasValue)
                throw new ArgumentException("GradeId is required.", nameof(leavePolicyDto.GradeId));

            var gradeIdInt2 = leavePolicyDto.GradeId.Value;
            var existingGrade2 = await _employeeGradeService.GetEmployeeGradeAsync(gradeIdInt2);
            if (existingGrade2 == null)
                throw new KeyNotFoundException("The specified employee grade does not exist.");

            // Validate employee grade is active
            if (!existingGrade2.IsActive)
                throw new ArgumentException("Employee Grade is inactive and cannot be assigned to a policy.");

            // Validate effective dates
            var nowDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var effectiveFrom = leavePolicyDto.EffectiveFrom;
            var effectiveTo = leavePolicyDto.EffectiveTo;

            if (effectiveFrom > effectiveTo)
                throw new ArgumentException("EffectiveFrom must be on or before EffectiveTo.", nameof(leavePolicyDto.EffectiveFrom));

            // Do not allow EffectiveTo in the past
            if (leavePolicyDto.EffectiveTo.HasValue && effectiveTo < nowDate)
                throw new ArgumentException("EffectiveTo cannot be in the past.", nameof(leavePolicyDto.EffectiveTo));

            // If Monthly accrual is set, it cannot exceed the Yearly allocation
            if (leavePolicyDto.IsMonthlyCredit && leavePolicyDto.MonthlyCredit.HasValue)
            {
                if (leavePolicyDto.MonthlyCredit.Value * 12 > leavePolicyDto.YearlyLeaveLimit)
                {
                    throw new ArgumentException("Monthly accrual cannot exceed the yearly allocation.");
                }
            }

            // Fetch existing policies for same company & grade to validate overlaps and duplicates. Exclude current policy.
            var existingPolicies = (await GetLeavePolicyAsync(leavePolicyDto.CompanyId, leavePolicyDto.BranchId, leavePolicyDto.EmpTypeId, leavePolicyDto.LeaveTypeId, leavePolicyDto.GradeId))
                                    .Where(p => p.LeavePolicyId != leavePolicyDto.LeavePolicyId)
                                    .ToList();

            // Check overlapping policies (excluding current)
            foreach (var existing in existingPolicies)
            {
                var existingFrom = existing.EffectiveFrom;
                var existingTo = existing.EffectiveTo;

                bool overlaps = effectiveFrom <= existingTo && existingFrom <= effectiveTo;
                if (overlaps)
                {
                    throw new InvalidOperationException("The specified effective period overlaps with an existing active policy for the same grade.");
                }
            }

            // Ensure new EffectiveFrom is after the last policy's EffectiveFrom (if any)
            if (existingPolicies.Any())
            {
                var latestStart = existingPolicies.Max(p => p.EffectiveFrom);
                if (effectiveFrom <= latestStart)
                {
                    throw new ArgumentException("EffectiveFrom must be later than the most recent policy's EffectiveFrom.", nameof(leavePolicyDto.EffectiveFrom));
                }
            }

            var updatedEntity = await _repository.UpdateLeavePolicyAsync(leavePolicyDto);

            return updatedEntity;
        }
    }
}