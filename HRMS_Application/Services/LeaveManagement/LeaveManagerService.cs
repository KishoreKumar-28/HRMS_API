using DocumentFormat.OpenXml.Spreadsheet;
using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.HolidayService;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.Shared;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.Response;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.Extensions.Options;


namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
    public class LeaveManagerService : ILeaveManagerService
    {
        private readonly IUserManagementService _userManagementService;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly ILeaveEntitlementService _leaveEntitlementService;
        private readonly ILeaveTransactionService _leaveTransactionService;
        private readonly ILeaveEmailService _leaveEmailService;
        private readonly IMaritalDataService _maritalDataService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly IAssignShiftService _assignShiftService;
        private readonly IHolidayService _holidayService;
        private readonly IMasterService _masterService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;
        private readonly IMaritalStatusMasterService _maritalStatusService;
        private readonly ICompOffRepository _compOffRepository;
        private readonly ILeaveNotificationService _leaveNotificationService;
        private readonly IConflictResolutionService _conflictResolutionService;
        private readonly IEmployeeGradeService _employeeGradeService;
        private readonly IEmployeeTypeService _employeeTypeService;
        private readonly IAttendancePunchService _attendancePunchService;
        private readonly IAttendancePunchRepository _attendancePunchRepository;
        private const int BackwardLeaveLimitDays = -60;
        private const int ForwardLeaveLimitDays = 180;
        private const int BulkCreditPageSize = 500;

        public LeaveManagerService(IUserManagementService userManagementService, ILeavePolicyService leavePolicyService, ILeaveEntitlementService leaveEntitlementService,
            ILeaveTransactionService leaveTransactionService, ILeaveEmailService leaveEmailService, IMaritalDataService maritalDataService,
            ILeaveTypeService leaveTypeService, IAssignShiftService assignShiftService, IHolidayService holidayService,
            IMasterService masterService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions,
            IMaritalStatusMasterService maritalStatusMasterService, ICompOffRepository compOffRepository,
            ILeaveNotificationService leaveNotificationService, IConflictResolutionService conflictResolutionService,
            IEmployeeGradeService employeeGradeService, IEmployeeTypeService employeeTypeService, IAttendancePunchService attendancePunchService,
            IAttendancePunchRepository attendancePunchRepository)
        {
            _userManagementService = userManagementService;
            _leavePolicyService = leavePolicyService;
            _leaveEntitlementService = leaveEntitlementService;
            _leaveTransactionService = leaveTransactionService;
            _leaveEmailService = leaveEmailService;
            _maritalDataService = maritalDataService;
            _leaveTypeService = leaveTypeService;
            _assignShiftService = assignShiftService;
            _holidayService = holidayService;
            _masterService = masterService;
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(permissions));
            _maritalStatusService = maritalStatusMasterService;
            _compOffRepository = compOffRepository;
            _leaveNotificationService = leaveNotificationService;
            _conflictResolutionService = conflictResolutionService ?? throw new ArgumentNullException(nameof(conflictResolutionService));
            _employeeGradeService = employeeGradeService ?? throw new ArgumentNullException(nameof(employeeGradeService));
            _employeeTypeService = employeeTypeService ?? throw new ArgumentNullException(nameof(employeeTypeService));
            _attendancePunchService = attendancePunchService ?? throw new ArgumentNullException(nameof(attendancePunchService));
            _attendancePunchRepository = attendancePunchRepository ?? throw new ArgumentNullException(nameof(attendancePunchRepository));
        }

        public async Task<List<LeaveEntitlementDto>> CreditEmployeeLeave(CreditLeaveRequest creditLeaveRequest, int createdBy)
        {
            AppLogger.Info($"CreditEmployeeLeave started for EmpId: {creditLeaveRequest?.EmpId}");
            try
            {
                if (creditLeaveRequest == null)
                {
                    throw new ArgumentNullException(nameof(creditLeaveRequest), "CreditLeaveRequest cannot be null.");
                }
                if (creditLeaveRequest.EmpId <= 0)
                {
                    throw new Exception("Invalid Employee ID.");
                }

                // 1. Fetch employee details using employeeId.
                var employee = await _userManagementService.GetUserListAsync(userId: creditLeaveRequest.EmpId);
                var employeeDetails = employee.FirstOrDefault() ?? throw new Exception("Employee not found");


                // Validation: LoggedIn User's CompanyId and BranchId and Employee's CompanyId and BranchId should match
                var loggedInUserCompanyId = _user.CompanyId();
                var loggedInUserBranchId = _user.BranchId();
                if (employeeDetails.CompanyId != loggedInUserCompanyId || employeeDetails.BranchId != loggedInUserBranchId)
                {
                    throw new ArgumentException("You cannot credit leave for employees belonging to another company or branch.");
                }

                // Get Employee Marital Status from MaritalDataService
                var maritalStatus = await _maritalDataService.GetMaritalDataListAsync(userId: employeeDetails.UserId);
                var maritalData = maritalStatus?.FirstOrDefault() ?? new();

                if (!(employeeDetails.IsActive ?? false))
                {
                    throw new Exception("Employee is inactive and not eligible for leave crediting");
                }

                // Check if employee type exists
                if (!employeeDetails.EmpTypeId.HasValue || employeeDetails.EmpTypeId.Value <= 0)
                {
                    throw new Exception("Employee type not found or not assigned");
                }


                // Fetch leave policies including grade filter
                var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(companyId: employeeDetails.CompanyId,
                                                                                      branchId: employeeDetails.BranchId,
                                                                                      empTypeId: employeeDetails.EmpTypeId.Value,
                                                                                      leaveTypeId: null,
                                                                                      gradeId: employeeDetails.GradeId);

                if (leavePolicies == null || !leavePolicies.Any())
                {
                    throw new Exception("No leave policies found for this employee type/grade");
                }

                // Only consider active policies whose effective period includes today
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var applicablePolicies = leavePolicies.Where(p => p.IsActive
                                                                    && (p.EffectiveFrom) <= today
                                                                    && (p.EffectiveTo ?? DateOnly.MaxValue) >= today)
                                                      .ToList();

                if (!applicablePolicies.Any())
                {
                    throw new Exception("No active leave policies found for this employee at this time.");
                }

                // Check if the employee already has all leave entitlements for the current year based on the leave policies associated.
                var existingEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                    empId: employeeDetails.UserId,
                    year: (short)DateTime.UtcNow.Year
                );

                // 3. For Each applicable Leave Policy for the EmployeeType/Create or update leave entitlement records in the database.
                foreach (var policy in applicablePolicies)
                {
                    // Skip if this leave type already has an active entitlement for the current year
                    if (existingEntitlements?.Any(e => e.LeaveTypeId == policy.LeaveTypeId && e.Year == DateTime.UtcNow.Year && e.IsActive) == true)
                    {
                        continue;
                    }

                    // Skip if the policy is for a different employee type
                    if (employeeDetails.EmpTypeId.HasValue && policy.EmpTypeId != employeeDetails.EmpTypeId.Value)
                        continue;

                    // Skip if the policy has gender restrictions and doesn't match the employee's gender
                    if (!string.IsNullOrEmpty(policy.Gender) && policy.Gender != employeeDetails.Gender)
                        continue;

                    // Skip if the policy has marital status restrictions and doesn't match the employee's marital status
                    var maritalStatusList = policy.MaritalStatusIds;
                    if (maritalStatusList != null && maritalStatusList.Count > 0 && maritalData != null)
                    {
                        if (!maritalStatusList.Contains(maritalData.MaritalStatusId))
                            continue;
                    }

                    // EXPIRY policies implementation.
                    DateTime? leaveExpiresOn = null;

                    if (policy.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
                    {
                        leaveExpiresOn = null;
                    }
                    else
                    {
                        if (!policy.ExpiryPeriod.HasValue || policy.ExpiryPeriod.Value <= 0)
                        {
                            throw new Exception("Leave policy expiry period must be greater than 0 when expiry type is 'In Days'");
                        }

                        if (policy.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_InDays))
                        {
                            var leaveExpiryDate = DateTime.UtcNow.AddDays(policy.ExpiryPeriod.Value);
                            leaveExpiresOn = new DateTime(DateTime.UtcNow.Year, leaveExpiryDate.Month, leaveExpiryDate.Day, 23, 59, 59, DateTimeKind.Utc);
                        }

                        if (policy.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_EndOfYear))
                        {
                            leaveExpiresOn = new DateTime(DateTime.UtcNow.Year, 12, 31, 23, 59, 59, DateTimeKind.Utc);
                        }
                    }

                    // Calculate Pro-Rata Leave Allocationz
                    var proRataResult = CalculateProRataLeaveAllocation(
                        policy,
                        employeeDetails.JoiningDate,
                        DateTime.UtcNow.Year
                    );

                    // Set Monthly Allocation if applicable
                    decimal? monthlyAllocation = null;
                    if (policy.IsMonthlyCredit)
                    {
                        monthlyAllocation = policy.MonthlyCredit;
                    }

                    // Create new entitlement
                    var newEntitlementDto = new LeaveEntitlementDto
                    {
                        EmpId = employeeDetails.UserId,
                        EmpTypeId = employeeDetails.EmpTypeId ?? 0,
                        LeaveTypeId = policy.LeaveTypeId,
                        Year = (short)DateTime.UtcNow.Year,
                        TotalAllocated = proRataResult.TotalAllocated,
                        MonthAllocation = monthlyAllocation,
                        LastCreditedMonth = (short)DateTime.UtcNow.Month,
                        TotalUsed = 0.0m,
                        Balance = 0.0m,
                        IsExpired = false,
                        ExpiresOn = leaveExpiresOn,
                        IsCarryForwardExpired = null,
                        CarryForward = null,
                        CarryForwardExpiry = null,
                        CreatedBy = createdBy,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    };

                    // Set leave balance
                    newEntitlementDto.Balance = await _leaveEntitlementService.GetLeaveBalance(newEntitlementDto);

                    await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlementDto);

                    AppLogger.Info($"Pro-rata leave credited for EmpId: {employeeDetails.UserId}, LeaveType: {policy.LeaveTypeId}, " +
                                   $"Full Yearly: {policy.YearlyLeaveLimit}, Pro-rated: {proRataResult.TotalAllocated}, " +
                                   $"Calculation Period: {proRataResult.CalculationStartDate:yyyy-MM-dd} to {proRataResult.CalculationEndDate:yyyy-MM-dd}, " +
                                   $"Months: {proRataResult.MonthsConsidered}");
                }

                // 4. Return the leave entitlement details
                var employeeEntitlement = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId: employeeDetails.UserId);
                AppLogger.Info($"CreditEmployeeLeave completed for EmpId: {creditLeaveRequest?.EmpId}");
                return employeeEntitlement.ToList();
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CreditEmployeeLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<LeaveValidationResult> ApplyLeave(ApplyLeaveRequest applyLeaveRequest, int userId)
        {
            AppLogger.Info($"ApplyLeave started for EmpId: {userId}");
            try
            {
                await _attendancePunchRepository.EnsureAttendanceNotFrozenAsync(userId, applyLeaveRequest.FromDate, applyLeaveRequest.ToDate, CancellationToken.None);

                var leaveDocumentUrl = string.Empty;
                var defaultTransactionStatus = LeaveStatusConstants.Pending;

                LeaveValidationResult canApply = await CanApplyLeave(userId, applyLeaveRequest.FromDate, applyLeaveRequest.FromLeaveDayPart, applyLeaveRequest.ToDate, applyLeaveRequest.LeaveTypeId, applyLeaveRequest.NumberOfDays, applyLeaveRequest.ToLeaveDayPart);

                // 2. Create a new leave transaction record.
                if (!canApply.CanApply)
                    return canApply;

                // Calculate number of days including both start and end dates with leave day parts
                var leaveDaysResponse = await CalculateLeaveDays(userId, applyLeaveRequest.LeaveTypeId, applyLeaveRequest.FromDate, applyLeaveRequest.FromLeaveDayPart, applyLeaveRequest.ToDate, applyLeaveRequest.ToLeaveDayPart);

                // Validate Leave document.
                if (applyLeaveRequest.IsMedicalLeave)
                {
                    if (applyLeaveRequest.LeaveDocument == null && applyLeaveRequest.LeaveDocument?.Length == 0)
                    {
                        return LeaveValidationResult.Invalid("Leave document is required for medical leave.");
                    }
                }

                // Upload Leave Document to Blob Storage if exists.
                if (applyLeaveRequest.LeaveDocument != null && applyLeaveRequest.LeaveDocument.Length > 0)
                {
                    var documentUrl = await _leaveTransactionService.UploadLeaveDocumentAsync(applyLeaveRequest.LeaveDocument, userId);
                    leaveDocumentUrl = documentUrl;
                }

                // Fetch employee details and leave policy to check auto-approval
                var employeeDetails = (await _userManagementService.GetUserListAsync(userId: userId)).FirstOrDefault();
                if (employeeDetails == null) return LeaveValidationResult.Invalid("Employee not found.");

                var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(
                    employeeDetails.CompanyId,
                    employeeDetails.BranchId,
                    employeeDetails.EmpTypeId ?? 0,
                    applyLeaveRequest.LeaveTypeId,
                    employeeDetails.GradeId);

                var leavePolicy = leavePolicies?.FirstOrDefault(lp => lp.IsActive
                    && lp.EffectiveFrom <= applyLeaveRequest.FromDate
                    && (lp.EffectiveTo ?? DateOnly.MaxValue) >= applyLeaveRequest.ToDate);


                if (leavePolicy == null)
                {
                    return LeaveValidationResult.Invalid("No active leave policy found or policy not effective for the requested dates.");
                }

                // Check if manager approval is required
                if (leavePolicy != null && !leavePolicy.RequiresManagerApproval)
                {
                    defaultTransactionStatus = LeaveStatusConstants.Approved;
                }

                LeaveTransactionDto leaveTransaction = new()
                {
                    EmpId = userId,
                    LeaveTypeId = applyLeaveRequest.LeaveTypeId,
                    FromDate = applyLeaveRequest.FromDate,
                    FromLeaveDayPart = applyLeaveRequest.FromLeaveDayPart,
                    ToDate = applyLeaveRequest.ToDate,
                    ToLeaveDayPart = applyLeaveRequest.ToLeaveDayPart,
                    NumberOfDays = leaveDaysResponse.TotalLeaveDays,
                    LeaveReason = applyLeaveRequest.LeaveReason,
                    LeaveStatus = defaultTransactionStatus,
                    EmergencyContact = applyLeaveRequest.EmergencyContact,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsMedicalLeave = applyLeaveRequest.IsMedicalLeave,
                    LeaveDocument = leaveDocumentUrl,
                    EmployeeContactNumber = applyLeaveRequest.EmployeeContactNumber,
                    IsRead = false,
                    StatusChangedBy = null
                };

                var createdLeaveTransaction = await _leaveTransactionService.CreateLeaveTransactionAsync(leaveTransaction);

                // Only update entitlement if auto-approved
                if (defaultTransactionStatus == LeaveStatusConstants.Approved)
                {
                    var leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                        createdLeaveTransaction.EmpId,
                        leaveTypeId: createdLeaveTransaction.LeaveTypeId);
                    var entitlement = leaveEntitlements?.FirstOrDefault(le => le.Year == DateTime.UtcNow.Year && le.LeaveTypeId == createdLeaveTransaction.LeaveTypeId);

                    if (entitlement != null)
                    {
                        entitlement.TotalUsed += createdLeaveTransaction.NumberOfDays;
                        entitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(entitlement);
                        await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);
                    }
                }

                // 4. Return success or failure status.
                var result = new LeaveValidationResult
                {
                    CanApply = true,
                    Success = true,
                    Data = createdLeaveTransaction
                };

                // Notify Reporting Manager if required
                if (!leavePolicy.RequiresManagerApproval && createdLeaveTransaction.LeaveStatus == LeaveStatusConstants.Approved)
                {
                    // Recalculate attendance for Auto-approval
                    await RecalculateAttendanceIfRequiredAsync(
                    leaveTransaction.LeaveTransactionId,
                    leaveTransaction.EmpId,
                    leaveTransaction.FromDate,
                    leaveTransaction.ToDate);

                    await _leaveNotificationService.NotifyLeaveApplicationResponse(createdLeaveTransaction);
                    await _leaveEmailService.SendLeaveResponse(createdLeaveTransaction);
                    AppLogger.Info($"Notification sent to employee for auto-approved leave request {createdLeaveTransaction.LeaveTransactionId}");
                }
                else
                {
                    await _leaveNotificationService.NotifyLeaveApplicationReview(createdLeaveTransaction);
                    await _leaveEmailService.SendForApproval(createdLeaveTransaction);
                    AppLogger.Info($"Notification sent to manager for leave request {createdLeaveTransaction.LeaveTransactionId}");
                }

                AppLogger.Info($"ApplyLeave completed for EmpId: {userId}");

                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ApplyLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<LeaveValidationResult> CanApplyLeave(int empId, DateOnly startDate, int fromLeaveDayPart, DateOnly endDate, int leaveTypeId, decimal numberOfDays, int? toLeaveDayPart)
        {
            AppLogger.Info($"CanApplyLeave started for EmpId: {empId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();

                var isProxy = empId != loggedInUserId;

                var canPerformActionSelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionSelf, new CancellationToken());
                if (!canPerformActionSelf)
                    return LeaveValidationResult.Invalid("You do not have permission to apply for leave.");

                if (isProxy)
                {
                    var canSelfOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionSelfOverride, new CancellationToken());
                    if (!canSelfOverride)
                        return LeaveValidationResult.Invalid("You do not have permission to apply leave on behalf of other employees.");
                }

                DateTime startDateTime = startDate.ToDateTime(TimeOnly.MinValue);
                DateTime endDateTime = endDate.ToDateTime(TimeOnly.MinValue);
                var currentDate = DateTime.UtcNow.Date;
                var leaveDaysResponse = await CalculateLeaveDays(empId, leaveTypeId, startDate, fromLeaveDayPart, endDate, toLeaveDayPart);
                decimal requestedDays = leaveDaysResponse.TotalLeaveDays;

                #region FetchRequiredData
                IEnumerable<UserDto>? employeeList = await _userManagementService.GetUserListAsync(userId: empId);
                UserDto? employee = employeeList.FirstOrDefault() ?? new();

                // Include gradeId when fetching leave policies so policies scoped to grade are returned
                IEnumerable<LeavePolicyDto>? leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(companyId: employee.CompanyId, branchId: employee.BranchId, empTypeId: employee.EmpTypeId ?? 0, leaveTypeId: null, gradeId: employee.GradeId);

                // Select the policy matching the leave type that is active and effective for the requested dates
                LeavePolicyDto? leavePolicy = leavePolicies?.FirstOrDefault(lp => lp.LeaveTypeId == leaveTypeId
                                                                                      && lp.IsActive
                                                                                      && (lp.EffectiveFrom) <= startDate
                                                                                      && (lp.EffectiveTo ?? DateOnly.MaxValue) >= endDate);

                var leaveTypes = await _leaveTypeService.GetAllLeaveTypesAsync();
                var optedLeaveType = leaveTypes.FirstOrDefault(lt => lt.LeaveTypeId == leaveTypeId) ?? new();

                IEnumerable<LeaveEntitlementDto>? leaveEntitlementsForType = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId, leaveTypeId: leaveTypeId);
                LeaveEntitlementDto? leaveEntitlementForType = leaveEntitlementsForType?.FirstOrDefault(le => le.LeaveTypeId == leaveTypeId && le.Year == DateTime.UtcNow.Year);

                IEnumerable<LeaveTransactionDto>? existingLeaves = await _leaveTransactionService.GetLeaveTransactionsByEmployeeIdAsync(empId);
                #endregion

                // Perform validation checks:
                // Check if the employee exists and is active.
                if (employee == null || !(employee.IsActive ?? false))
                    return LeaveValidationResult.Invalid("Employee is invalid or inactive.");

                // Check if employee type exists
                if (!employee.EmpTypeId.HasValue || employee.EmpTypeId.Value <= 0)
                    return LeaveValidationResult.Invalid("Employee type not found or not assigned.");

                // Check if the leave type is valid
                if (optedLeaveType == null || optedLeaveType.LeaveTypeId <= 0)
                    return LeaveValidationResult.Invalid("Invalid leave type.");

                // Validate Leave Type is active
                if (!optedLeaveType.IsActive)
                    return LeaveValidationResult.Invalid("Selected Leave Type is inactive and cannot be used.");

                // Validate Employee Type is active
                if (employee.EmpTypeId.HasValue)
                {
                    var employeeType = await _employeeTypeService.GetEmployeeTypeAsync(employee.EmpTypeId.Value);
                    if (employeeType == null || !employeeType.IsActive)
                        return LeaveValidationResult.Invalid("Employee Type is inactive. Please select an active Employee Type.");
                }

                // Validate Employee Grade is active
                var employeeGrade = await _employeeGradeService.GetEmployeeGradeAsync(employee.GradeId);
                if (employeeGrade == null || !employeeGrade.IsActive)
                    return LeaveValidationResult.Invalid("Employee Grade is inactive and cannot be used for leave application.");


                // Check if employee type has associated leave policies
                if (leavePolicies == null || !leavePolicies.Any())
                    return LeaveValidationResult.Invalid("Leave type not applicable for this employee.");

                // Ensure we found a policy for the specific leave type that is active and effective for the requested dates
                if (leavePolicy == null || !leavePolicy.IsActive)
                {
                    return LeaveValidationResult.Invalid("No active leave policy found for this employee or not effective for requested dates.");
                }

                // Check Employee Type restriction in Leave Policy
                if (leavePolicy.EmpTypeId != employee.EmpTypeId)
                {
                    return LeaveValidationResult.Invalid("Leave type not applicable for this employee type.");
                }

                // Check if the leave policy is applicable for the employee grade
                if (leavePolicy != null && leavePolicy.GradeId.HasValue && leavePolicy.GradeId.Value > 0)
                {
                    if (employee.GradeId != leavePolicy.GradeId.Value)
                    {
                        return LeaveValidationResult.Invalid("Leave type not applicable for this employee's grade.");
                    }
                }

                // Check Gender restriction in Leave Policy
                if (!string.IsNullOrEmpty(leavePolicy?.Gender) && string.IsNullOrWhiteSpace(leavePolicy.Gender))
                {
                    var employeeGender = employee.Gender ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(employeeGender) || !leavePolicy.Gender.Contains(employeeGender))
                    {
                        return LeaveValidationResult.Invalid("Leave type not applicable based on employee's gender.");
                    }
                }

                // Check Marital Status restriction in Leave Policy
                var maritalStatusList = leavePolicy?.MaritalStatusIds;
                if (maritalStatusList != null && maritalStatusList.Count > 0)
                {
                    // What if the employee does not have MaritalData record?
                    var maritalStatusData = await _maritalDataService.GetMaritalDataListAsync(userId: empId);
                    var maritalData = maritalStatusData?.FirstOrDefault() ?? new();
                    if (!maritalStatusList.Contains(maritalData.MaritalStatusId))
                    {
                        return LeaveValidationResult.Invalid("Leave type not applicable based on employee's marital status.");
                    }
                }

                // Check if the leave entitlement is expiredOn or not active
                if (leaveEntitlementForType == null || (leaveEntitlementForType.ExpiresOn.HasValue && leaveEntitlementForType.ExpiresOn.Value < DateTime.UtcNow) || !leaveEntitlementForType.IsActive)
                    return LeaveValidationResult.Invalid("Leave entitlement is expired or inactive.");

                #region LeaveDatesValidation

                // Validate the leave request dates.
                if (startDateTime > endDateTime)
                    return LeaveValidationResult.Invalid("Invalid leave range.");

                // Validate Leave application Backward and Forward dates
                // Backward leave requests are allowed only up to 60 days from the current date.
                // Forward leave requests are allowed only up to 180 days from the current date.
                var backwardLimitDate = currentDate.AddDays(BackwardLeaveLimitDays);
                var forwardLimitDate = currentDate.AddDays(ForwardLeaveLimitDays);
                if (startDateTime < backwardLimitDate)
                {
                    return LeaveValidationResult.Invalid("Leave cannot be applied for dates earlier than 60 days from today.");
                }
                if (startDateTime > forwardLimitDate)
                {
                    return LeaveValidationResult.Invalid("Leave cannot be applied for dates beyond 180 days from today.");
                }

                // Leave Future Date Policy Check
                if (startDateTime > DateTime.UtcNow.Date && !leavePolicy.AllowFutureDate)
                {
                    return LeaveValidationResult.Invalid($"{optedLeaveType.LeaveTypeName} type cannot be applied for future dates.");
                }

                // Ensure the leave dates do not overlap with any existing leaves.
                bool hasOverlap = existingLeaves.Any(leave =>
                {
                    DateTime leaveStart = leave.FromDate.ToDateTime(TimeOnly.MinValue);
                    DateTime leaveEnd = leave.ToDate.ToDateTime(TimeOnly.MinValue);
                    return (startDateTime <= leaveEnd) && (endDateTime >= leaveStart) &&
                          (leave.LeaveStatus == LeaveStatusConstants.Approved || leave.LeaveStatus == LeaveStatusConstants.Pending);
                });
                if (hasOverlap)
                    return LeaveValidationResult.Invalid("Leave dates overlap with existing leave requests.");

                // Validate LeaveDayPart
                // If FromLeaveDayPart is FirstHalf the startDate and endDate date should be the same
                if (fromLeaveDayPart == LeaveDayPartConstants.FirstHalf && startDate != endDate)
                {
                    return LeaveValidationResult.Invalid("FirstHalf leave must be taken on the same day.");
                }

                // If FromLeaveDayPart is SecondHalf the toLeaveDayPart must be FirstHalf or Full Day when startDate is less than endDate
                if (fromLeaveDayPart == LeaveDayPartConstants.SecondHalf && toLeaveDayPart.HasValue && toLeaveDayPart != LeaveDayPartConstants.FirstHalf && toLeaveDayPart != LeaveDayPartConstants.FullDay && startDate < endDate)
                {
                    return LeaveValidationResult.Invalid("SecondHalf leave must be followed by FirstHalf or FullDay leave.");
                }

                // If FromLeaveDayPart is FullDay the toLeaveDayPart must be FirstHalf or FullDay
                if (fromLeaveDayPart == LeaveDayPartConstants.FullDay && toLeaveDayPart.HasValue && toLeaveDayPart != LeaveDayPartConstants.FirstHalf && toLeaveDayPart != LeaveDayPartConstants.FullDay)
                {
                    return LeaveValidationResult.Invalid("FullDay leave must be followed by FirstHalf or FullDay leave.");
                }

                // Validate number of days including both start and end dates with leave day parts
                if (numberOfDays != requestedDays)
                {
                    return LeaveValidationResult.Invalid("Number of days is incorrect.");
                }

                #endregion


                // Check if the requested leave days exceed the available balance and no loss of pay entitlement
                if (requestedDays > leaveEntitlementForType.Balance)
                {
                    // Get LOP Leave Type Id
                    var lopLeaveTypeId = leaveTypes.FirstOrDefault(lt => lt.ShortCode == LeaveConstants.LeaveTypeCodeLossOfPay)?.LeaveTypeId ?? 0;
                    // Check if the employee has LOP entitlement for the current year
                    var lopEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId, leaveTypeId: lopLeaveTypeId);
                    var lopEntitlementForType = lopEntitlements?.FirstOrDefault(le => le.LeaveTypeId == lopLeaveTypeId && le.Year == DateTime.UtcNow.Year);
                    if (lopEntitlementForType == null)
                    {
                        return LeaveValidationResult.Invalid("Insufficient leave balance and no Loss of Pay entitlement available.");
                    }
                }

                // All checks passed
                AppLogger.Info($"CanApplyLeave completed for EmpId: {empId}");
                return LeaveValidationResult.Valid();
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CanApplyLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<PagedResult<LeaveTransactionDto>> GetLeaveHistory(LeaveHistoryQuery query)
        {
            AppLogger.Info($"GetLeaveHistory started for EmpId: {query?.EmpId}");
            try
            {
                // Ensure query is not null before accessing its properties
                if (query == null)
                {
                    return new PagedResult<LeaveTransactionDto>();
                }

                // Get Current Logged in User ID
                var loggedInUserId = _user.UserIdInt();
                Guid loggedInUserCompanyId = _user.CompanyId();

                var dbQuery = new LeaveHistoryQuery();

                bool canViewSelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveViewSelf);
                bool canViewTeam = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveViewTeam);
                bool canViewCompany = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveViewCompany);

                // Always prioritize self access if query requests only own records
                if (query.EmpId.HasValue && query.EmpId.Value == loggedInUserId && canViewSelf)
                {
                    dbQuery.EmpId = loggedInUserId;
                }
                // If ViewLeaveTeam is true, fetch leave records for all team members under the current user's supervision
                else if (query.ReportingManagerId.HasValue && query.ReportingManagerId.Value == loggedInUserId && canViewTeam)
                {
                    // Get all team member user IDs reporting to current user
                    var teamUserIds = await _user.GetReportingTeamUserIdsAsync(loggedInUserId, CancellationToken.None);

                    if (teamUserIds != null && teamUserIds.Count > 0)
                    {
                        dbQuery.ReportingManagerId = loggedInUserId;
                    }
                }
                else if (query.CompanyId.HasValue && query.CompanyId.Value == loggedInUserCompanyId && canViewCompany)
                {
                    // Company-wide access, no need to filter by EmpId or ReportingManagerId
                    dbQuery.CompanyId = loggedInUserCompanyId;
                }
                else
                {
                    // No permissions to view leave records
                    return new PagedResult<LeaveTransactionDto>();
                }

                // Assign other filters from the query
                dbQuery.Status = query.Status;
                dbQuery.PageNumber = query.PageNumber;
                dbQuery.PageSize = query.PageSize;
                dbQuery.SortBy = query.SortBy;
                dbQuery.SortOrder = query.SortOrder;
                dbQuery.SearchTerm = query.SearchTerm;
                dbQuery.FromDate = query.FromDate;
                dbQuery.ToDate = query.ToDate;

                var leaveHistory = await _leaveTransactionService.GetLeaveTransactionsAsync(dbQuery);

                AppLogger.Info($"GetLeaveHistory completed for EmpId: {query?.EmpId}");
                return leaveHistory ?? new PagedResult<LeaveTransactionDto>();
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetLeaveHistory: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> ApproveLeave(long LeaveTransactionId, int approvedBy, string? remarks = null)
        {
            AppLogger.Info($"ApproveLeave started for LeaveTransactionId: {LeaveTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();
                var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

                var leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(LeaveTransactionId);
                if (leaveTransaction == null)
                    throw new ArgumentException("Cannot approve leave request. Leave transaction not found.");

                await _attendancePunchRepository.EnsureAttendanceNotFrozenAsync(leaveTransaction.EmpId, leaveTransaction.FromDate, leaveTransaction.ToDate, CancellationToken.None);

                // Check Permission (normal approver OR superuser override)
                var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApprover);
                var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApproverOverride);
                if (!canApprove && !canOverride)
                    throw new ArgumentException("Cannot approve leave request. User does not have permission.");

                // Validate if the leave application is already approved/rejected
                if (leaveTransaction.LeaveStatus != LeaveStatusConstants.Pending)
                    throw new InvalidOperationException("Only pending leave applications can be approved.");

                // Set remarks if provided
                if (!string.IsNullOrWhiteSpace(remarks))
                {
                    leaveTransaction.Remarks = remarks;
                }

                if (canOverride)
                {
                    var loggedInUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;

                    var proxyActor = string.IsNullOrWhiteSpace(loggedInUserName)
                        ? loggedInUserId.ToString()
                        : $"{loggedInUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyApprove (override) by {proxyActor} at {DateTime.UtcNow:O}";
                    leaveTransaction.Remarks = string.IsNullOrWhiteSpace(leaveTransaction.Remarks)
                        ? proxyNote
                        : $"{leaveTransaction.Remarks}\n{proxyNote}";

                    leaveTransaction.ActionByUserName = loggedInUserName;
                }
                else
                {
                    var approverUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;
                    leaveTransaction.ActionByUserName = approverUserName;
                }

                var isProxy = approvedBy != loggedInUserId;
                if (isProxy && !canOverride)
                    throw new ArgumentException("Cannot approve leave request on behalf of others. User does not have proxy permission.");

                // Check is Reporting Manager unless superuser override is granted
                if (!canOverride)
                {
                    var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(approvedBy, new());
                    if (!reportingTeamUserIds.Contains(leaveTransaction.EmpId))
                        throw new ArgumentException("Cannot approve leave request. Approver is not a reporting manager.");
                }

                // Validate the leave application exists and is pending approval.
                if (leaveTransaction.LeaveStatus != LeaveStatusConstants.Pending)
                    throw new ArgumentException("Cannot approve leave request. Leave already approved.");

                // Validate Leave application Backward and Forward dates
                // Backward leave requests are allowed only up to 60 days from the current date.
                // Forward leave requests are allowed only up to 180 days from the current date.
                var backwardLimitDate = currentDate.AddDays(BackwardLeaveLimitDays);
                var forwardLimitDate = currentDate.AddDays(ForwardLeaveLimitDays);
                if (leaveTransaction.FromDate < backwardLimitDate)
                {
                    throw new ArgumentException($"Leave cannot be approved for dates earlier than {BackwardLeaveLimitDays} days from today.");
                }
                if (leaveTransaction.FromDate > forwardLimitDate)
                {
                    throw new ArgumentException($"Leave cannot be approved for dates beyond {ForwardLeaveLimitDays} days from today.");
                }

                // Check for overlapping approved WFH requests and revoke them using ConflictResolutionService
                AppLogger.Info($"Checking for overlapping WFH requests for EmpId: {leaveTransaction.EmpId}, Leave period: {leaveTransaction.FromDate} to {leaveTransaction.ToDate}");

                var revokedWfhCount = await _conflictResolutionService.RevokeConflictingWfhAsync(
                    LeaveTransactionId,
                    leaveTransaction.EmpId,
                    leaveTransaction.FromDate,
                    leaveTransaction.ToDate,
                    loggedInUserId
                );

                if (revokedWfhCount > 0)
                {
                    AppLogger.Info($"Successfully revoked {revokedWfhCount} conflicting WFH request(s)");
                }

                // Validate Employee Details
                var employeeDetails = (await _userManagementService.GetUserListAsync(userId: leaveTransaction.EmpId)).FirstOrDefault();
                if (employeeDetails == null)
                    throw new ArgumentException("Employee not found.");

                // Validate Employee Grade is active
                var employeeGrade = await _employeeGradeService.GetEmployeeGradeAsync(employeeDetails.GradeId);
                if (employeeGrade == null || !employeeGrade.IsActive)
                {
                    throw new ArgumentException("Employee Grade is inactive and cannot be assigned to a policy. Leave request cannot be approved.");
                }

                // Validate Employee Type is active
                if (employeeDetails.EmpTypeId.HasValue)
                {
                    var employeeType = await _employeeTypeService.GetEmployeeTypeAsync(employeeDetails.EmpTypeId.Value);
                    if (employeeType == null || !employeeType.IsActive)
                    {
                        throw new ArgumentException("Employee Type is inactive. Please ensure employee has an active Employee Type before approving.");
                    }
                }

                // Get LOP Leave Type Id
                var leaveTypes = await _leaveTypeService.GetAllLeaveTypesAsync();
                var lopLeaveTypeId = leaveTypes.FirstOrDefault(lt => lt.ShortCode == LeaveConstants.LeaveTypeCodeLossOfPay)?.LeaveTypeId ?? 0;

                // Validate Leave Type is active
                var leaveTypeForApproval = leaveTypes.FirstOrDefault(lt => lt.LeaveTypeId == leaveTransaction.LeaveTypeId);
                if (leaveTypeForApproval == null || !leaveTypeForApproval.IsActive)
                {
                    throw new ArgumentException("Selected Leave Type is inactive and cannot be used. Leave request cannot be approved.");
                }

                // Get Leave entitlement details
                var leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(leaveTransaction.EmpId, leaveTypeId: leaveTransaction.LeaveTypeId);
                var entitlement = leaveEntitlements.FirstOrDefault(le => le.Year == DateTime.UtcNow.Year && le.LeaveTypeId == leaveTransaction.LeaveTypeId);
                if (entitlement == null)
                    throw new ArgumentException("Cannot approve leave request. Leave entitlement not found.");

                // Get LOP Entitlement for the user
                var lopEntitlementUser = leaveEntitlements.FirstOrDefault(le => le.Year == DateTime.UtcNow.Year && le.LeaveTypeId == lopLeaveTypeId);

                // Get Calculated Leave Days
                var leaveDaysResponse = await CalculateLeaveDays(
                    leaveTransaction.EmpId,
                    leaveTransaction.LeaveTypeId,
                    leaveTransaction.FromDate,
                    leaveTransaction.FromLeaveDayPart,
                    leaveTransaction.ToDate,
                    leaveTransaction.ToLeaveDayPart
                );

                // Check and Assign LOP leave when the leave balance is insufficient
                if (entitlement.Balance < leaveTransaction.NumberOfDays)
                {
                    decimal approvedDays = entitlement.Balance;
                    decimal remainingDays = leaveDaysResponse.ExceedingDays;

                    if (approvedDays <= 0)
                    {
                        // LOSS OF PAY LEAVE ONLY 

                        // No balance available. So by default all days will be treated as LOP
                        // Check if this User has LOP Entitlement for the current year
                        if (lopEntitlementUser == null)
                            throw new ArgumentException("Cannot approve leave request. Loss of Pay Entitlement not found for the employee.");

                        entitlement = null;

                        // Update LOP entitlement for all days
                        lopEntitlementUser.TotalUsed += leaveTransaction.NumberOfDays;
                        lopEntitlementUser.Balance = await _leaveEntitlementService.GetLeaveBalance(lopEntitlementUser);

                        await _leaveEntitlementService.UpdateLeaveEntitlementAsync(lopEntitlementUser);

                        // If no balance left, approve all days as LOP so change the leave type of the current request to LOP
                        // Update the leave transaction record to mark it as approved for LOP
                        leaveTransaction.LeaveTypeId = lopLeaveTypeId;
                        leaveTransaction.LeaveStatus = LeaveStatusConstants.Approved;
                        leaveTransaction.NumberOfDays = approvedDays;
                        leaveTransaction.StatusChangedBy = approvedBy;
                        leaveTransaction.UpdatedAt = DateTime.UtcNow;

                        leaveTransaction.EditedBy = loggedInUserId;

                        var updatedLeaveTransactionLop = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

                        // Recalculate attendance 
                        await RecalculateAttendanceIfRequiredAsync(
                        leaveTransaction.LeaveTransactionId,
                        leaveTransaction.EmpId,
                        leaveTransaction.FromDate,
                        leaveTransaction.ToDate);

                        // Notify the employee on the leave application approval. ( LOP )
                        await _leaveNotificationService.NotifyLeaveApplicationResponse(updatedLeaveTransactionLop);
                        await _leaveEmailService.SendLeaveResponse(updatedLeaveTransactionLop);

                        AppLogger.Info($"ApproveLeave completed for LeaveTransactionId: {LeaveTransactionId}");
                    }
                    else
                    {
                        // THE REQUESTED LEAVE TYPE + LOSS OF PAY LEAVE

                        // Update entitlement for approved days
                        entitlement.TotalUsed += approvedDays;
                        entitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(entitlement);

                        await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);

                        // Update the leave transaction record to mark it as approved for the approved days.
                        // Reduce from and to dates based on approved days
                        DateOnly newToDate = leaveTransaction.FromDate;
                        int newToLeaveDayPart = leaveTransaction.FromLeaveDayPart;
                        decimal daysCounted = 0.0m;
                        for (DateOnly date = leaveTransaction.FromDate; date <= leaveTransaction.ToDate; date = date.AddDays(1))
                        {
                            if (daysCounted >= approvedDays)
                                break;
                            // Determine the leave day part for the current date
                            int dayPart = LeaveDayPartConstants.FullDay;
                            if (date == leaveTransaction.FromDate)
                                dayPart = leaveTransaction.FromLeaveDayPart;
                            else if (date == leaveTransaction.ToDate)
                                dayPart = leaveTransaction.ToLeaveDayPart ?? LeaveDayPartConstants.FullDay;
                            // Calculate the number of leave days for the current date
                            decimal dailyLeaveDays = dayPart == LeaveDayPartConstants.FullDay ? 1.0m : 0.5m;
                            if (daysCounted + dailyLeaveDays > approvedDays)
                            {
                                // If adding this day's leave exceeds approved days, adjust the day part
                                if (approvedDays - daysCounted == 0.5m)
                                {
                                    newToLeaveDayPart = LeaveDayPartConstants.FirstHalf;
                                }
                                else
                                {
                                    newToLeaveDayPart = LeaveDayPartConstants.FullDay;
                                }
                                break;
                            }
                            else
                            {
                                newToDate = date;
                                newToLeaveDayPart = dayPart;
                                daysCounted += dailyLeaveDays;
                            }
                        }

                        leaveTransaction.ToDate = newToDate;
                        leaveTransaction.ToLeaveDayPart = newToLeaveDayPart;
                        leaveTransaction.LeaveStatus = LeaveStatusConstants.Approved;
                        leaveTransaction.NumberOfDays = approvedDays;
                        leaveTransaction.StatusChangedBy = approvedBy;
                        leaveTransaction.UpdatedAt = DateTime.UtcNow;
                        leaveTransaction.EditedBy = loggedInUserId;
                        leaveTransaction.IsRead = true;

                        var updatedLeaveTransactionReqLeave = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

                        // Recalculate attendance 
                        await RecalculateAttendanceIfRequiredAsync(
                        leaveTransaction.LeaveTransactionId,
                        leaveTransaction.EmpId,
                        leaveTransaction.FromDate,
                        leaveTransaction.ToDate);

                        // Notify the employee on the leave application approval.( Requested Leave )
                        await _leaveNotificationService.NotifyLeaveApplicationResponse(updatedLeaveTransactionReqLeave);
                        await _leaveEmailService.SendLeaveResponse(updatedLeaveTransactionReqLeave);

                        if (lopEntitlementUser != null)
                        {
                            // Update LOP entitlement for remaining days
                            lopEntitlementUser.TotalUsed += remainingDays;
                            lopEntitlementUser.Balance = await _leaveEntitlementService.GetLeaveBalance(lopEntitlementUser);

                            await _leaveEntitlementService.UpdateLeaveEntitlementAsync(lopEntitlementUser);

                            // Create a Loss of Pay leave transaction for the remaining days if applicable.
                            var lopTransaction = new LeaveTransactionDto
                            {
                                EmpId = leaveTransaction.EmpId,
                                LeaveTypeId = lopLeaveTypeId,
                                FromDate = leaveTransaction.FromDate,
                                FromLeaveDayPart = leaveTransaction.FromLeaveDayPart,
                                ToDate = leaveTransaction.ToDate,
                                ToLeaveDayPart = leaveTransaction.ToLeaveDayPart,
                                NumberOfDays = remainingDays,
                                LeaveReason = leaveTransaction.LeaveReason,
                                Remarks = leaveTransaction.Remarks,
                                LeaveStatus = LeaveStatusConstants.Pending,
                                EmergencyContact = leaveTransaction.EmergencyContact,
                                CreatedBy = leaveTransaction.CreatedBy,
                                CreatedAt = DateTime.UtcNow,
                                IsActive = true,
                                IsMedicalLeave = leaveTransaction.IsMedicalLeave,
                                LeaveDocument = leaveTransaction.LeaveDocument
                            };

                            await _leaveTransactionService.CreateLeaveTransactionAsync(lopTransaction);

                            // Update LOP transaction to approved directly
                            lopTransaction.LeaveStatus = LeaveStatusConstants.Approved;
                            lopTransaction.IsRead = true;
                            lopTransaction.StatusChangedBy = approvedBy;
                            lopTransaction.UpdatedAt = DateTime.UtcNow;
                            lopTransaction.EditedBy = loggedInUserId;

                            var updatedLeaveTransactionReqPlusLop = await _leaveTransactionService.UpdateLeaveTransactionAsync(lopTransaction);

                            // Recalculate attendance for the LOP leave transaction
                            await RecalculateAttendanceIfRequiredAsync(
                            leaveTransaction.LeaveTransactionId,
                            leaveTransaction.EmpId,
                            leaveTransaction.FromDate,
                            leaveTransaction.ToDate);

                            // Notify the employee on the leave application approval. ( LOP )
                            await _leaveNotificationService.NotifyLeaveApplicationResponse(updatedLeaveTransactionReqPlusLop);
                            await _leaveEmailService.SendLeaveResponse(updatedLeaveTransactionReqPlusLop);
                        }
                    }

                    AppLogger.Info($"ApproveLeave completed for LeaveTransactionId: {LeaveTransactionId}");
                    return true;
                }
                else
                {
                    // Sufficient balance available. Approve normally.
                    // Update entitlement
                    entitlement.TotalUsed += leaveTransaction.NumberOfDays;
                    entitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(entitlement);
                    await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);

                    // Update the leave transaction record to mark it as approved
                    leaveTransaction.LeaveStatus = LeaveStatusConstants.Approved;
                    leaveTransaction.StatusChangedBy = approvedBy;
                    leaveTransaction.UpdatedAt = DateTime.UtcNow;
                    leaveTransaction.EditedBy = loggedInUserId;
                    leaveTransaction.IsRead = true;
                    var updatedLeaveTransaction = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

                    // Recalculate attendance for the approved leave period
                    await RecalculateAttendanceIfRequiredAsync(
                    leaveTransaction.LeaveTransactionId,
                    leaveTransaction.EmpId,
                    leaveTransaction.FromDate,
                    leaveTransaction.ToDate);

                    // Notify the employee on the leave application approval. ( Requested Leave )
                    await _leaveNotificationService.NotifyLeaveApplicationResponse(updatedLeaveTransaction);
                    await _leaveEmailService.SendLeaveResponse(updatedLeaveTransaction);

                    AppLogger.Info($"ApproveLeave completed for LeaveTransactionId: {LeaveTransactionId}");

                    return true;
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ApproveLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> RejectLeave(long leaveTransactionId, int rejectedBy, string? remarks = null)
        {
            AppLogger.Info($"RejectLeave started for LeaveTransactionId: {leaveTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();

                var leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(leaveTransactionId);
                if (leaveTransaction == null)
                    throw new KeyNotFoundException("Leave transaction not found.");

                await _attendancePunchRepository.EnsureAttendanceNotFrozenAsync(leaveTransaction.EmpId, leaveTransaction.FromDate, leaveTransaction.ToDate, CancellationToken.None);

                // Check Permission (normal approver OR superuser override)
                var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApprover);
                var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApproverOverride);
                if (!canApprove && !canOverride)
                    throw new ArgumentException("Cannot reject leave request. User does not have permission.");

                // Validate if the leave application is already approved/rejected
                if (leaveTransaction.LeaveStatus != LeaveStatusConstants.Pending)
                    throw new InvalidOperationException("Only pending leave applications can be rejected.");

                // Set remarks if provided
                if (!string.IsNullOrWhiteSpace(remarks))
                {
                    leaveTransaction.Remarks = remarks;
                }

                if (canOverride)
                {
                    var loggedInUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;

                    var proxyActor = string.IsNullOrWhiteSpace(loggedInUserName)
                        ? loggedInUserId.ToString()
                        : $"{loggedInUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyReject by {proxyActor} at {DateTime.UtcNow:O}";
                    leaveTransaction.Remarks = string.IsNullOrWhiteSpace(leaveTransaction.Remarks)
                        ? proxyNote
                        : $"{leaveTransaction.Remarks}\n{proxyNote}";

                    leaveTransaction.ActionByUserName = loggedInUserName;
                }
                else
                {
                    var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;
                    leaveTransaction.ActionByUserName = actorUserName;
                }

                var isProxy = rejectedBy != loggedInUserId;
                if (isProxy && !canOverride)
                    throw new ArgumentException("Cannot reject leave request on behalf of others. User does not have proxy permission.");

                // Check is Reporting Manager unless superuser override is granted
                if (!canOverride)
                {
                    var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(rejectedBy, new());
                    if (!reportingTeamUserIds.Contains(leaveTransaction.EmpId))
                        return false;
                }

                // Mark as rejected
                leaveTransaction.LeaveStatus = LeaveStatusConstants.Rejected;
                leaveTransaction.StatusChangedBy = rejectedBy;
                leaveTransaction.IsRead = true;
                leaveTransaction.UpdatedAt = DateTime.UtcNow;
                leaveTransaction.EditedBy = loggedInUserId;

                var updatedLeaveTransaction = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

                // Notify the employee on the leave application rejection.
                await _leaveNotificationService.NotifyLeaveApplicationResponse(updatedLeaveTransaction);
                await _leaveEmailService.SendLeaveResponse(updatedLeaveTransaction);

                AppLogger.Info($"RejectLeave completed for LeaveTransactionId: {leaveTransactionId}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in RejectLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> RevokeLeave(long LeaveTransactionId, int cancelledBy, string? remarks = null)
        {
            AppLogger.Info($"RevokeLeave started for LeaveTransactionId: {LeaveTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();

                // 1. Validate the leave application exists and is pending approval.
                LeaveTransactionDto? leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(LeaveTransactionId);
                if (leaveTransaction == null)
                    throw new KeyNotFoundException("Leave transaction not found.");

                await _attendancePunchRepository.EnsureAttendanceNotFrozenAsync(leaveTransaction.EmpId, leaveTransaction.FromDate, leaveTransaction.ToDate, CancellationToken.None);

                // Check Permission
                var canPerformActionSelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionSelf, new CancellationToken());
                var canPerformActionApprover = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApprover, new CancellationToken());
                var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApproverOverride, new CancellationToken());

                if (!canPerformActionSelf && !canPerformActionApprover && !canOverride)
                {
                    return false;
                }

                // Validate if the leave application status is approved. Only pending leave applications can be revoked.
                if (leaveTransaction.LeaveStatus != LeaveStatusConstants.Approved)
                    throw new InvalidOperationException("Only approved leave applications can be revoked.");

                // Append revoke remarks if provided
                if (!string.IsNullOrWhiteSpace(remarks))
                {
                    if (string.IsNullOrWhiteSpace(leaveTransaction.Remarks))
                    {
                        leaveTransaction.Remarks = $"Revoke Remarks Below:\n{remarks}";
                    }
                    else
                    {
                        leaveTransaction.Remarks = $"{leaveTransaction.Remarks}\nRevoke Remarks Below:\n{remarks}";
                    }
                }

                if (canOverride)
                {
                    var loggedInUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;

                    var proxyActor = string.IsNullOrWhiteSpace(loggedInUserName)
                        ? loggedInUserId.ToString()
                        : $"{loggedInUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyRevoke by {proxyActor} at {DateTime.UtcNow:O}";
                    leaveTransaction.Remarks = string.IsNullOrWhiteSpace(leaveTransaction.Remarks)
                        ? proxyNote
                        : $"{leaveTransaction.Remarks}\n{proxyNote}";

                    leaveTransaction.ActionByUserName = loggedInUserName;
                }
                else
                {
                    var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;
                    leaveTransaction.ActionByUserName = actorUserName;
                }

                // Validate if the leave application status is approved. Only pending leave applications can be revoked.
                if (leaveTransaction.LeaveStatus != LeaveStatusConstants.Approved)
                    throw new InvalidOperationException("Only approved leave applications can be revoked.");

                // 2. If the leave is approved, Revokes the leave transaction.
                if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Approved)
                {
                    leaveTransaction.LeaveStatus = LeaveStatusConstants.Revoked;
                    leaveTransaction.StatusChangedBy = cancelledBy;
                    leaveTransaction.IsRead = true;
                    leaveTransaction.UpdatedAt = DateTime.UtcNow;
                    leaveTransaction.EditedBy = loggedInUserId;

                    var updatedLeaveTransaction = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

                    // RevokeLeave should restore used leave
                    var leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(leaveTransaction.EmpId, leaveTypeId: leaveTransaction.LeaveTypeId);
                    var entitlement = leaveEntitlements.FirstOrDefault(le => le.Year == DateTime.UtcNow.Year && le.LeaveTypeId == leaveTransaction.LeaveTypeId);
                    if (entitlement == null)
                    {
                        return false;
                    }
                    else
                    {
                        entitlement.TotalUsed -= leaveTransaction.NumberOfDays;
                        entitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(entitlement);
                        await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);
                    }

                    // Recalculate attendance for the revoked leave period
                    await RecalculateAttendanceIfRequiredAsync(
                    leaveTransaction.LeaveTransactionId,
                    leaveTransaction.EmpId,
                    leaveTransaction.FromDate,
                    leaveTransaction.ToDate);

                    AppLogger.Info($"RevokeLeave completed for LeaveTransactionId: {LeaveTransactionId}");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in RevokeLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> WithdrawLeave(long LeaveTransactionId, int withdrawnBy)
        {
            AppLogger.Info($"WithdrawLeave started for LeaveTransactionId: {LeaveTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();

                // 1. Validate the leave application exists and is pending approval.
                LeaveTransactionDto? leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(LeaveTransactionId);
                if (leaveTransaction == null)
                    throw new KeyNotFoundException("Leave transaction not found.");

                await _attendancePunchRepository.EnsureAttendanceNotFrozenAsync(leaveTransaction.EmpId, leaveTransaction.FromDate, leaveTransaction.ToDate, CancellationToken.None);

                // Check Permission
                var canPerformActionSelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionSelf, new CancellationToken());
                var canSelfOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionSelfOverride, new CancellationToken());

                var isProxy = leaveTransaction.EmpId != loggedInUserId;

                // Self users can withdraw only their own leave.
                // Proxy withdraw is allowed only via LeaveActionSelfOverride.
                if ((isProxy && !canSelfOverride) || (!isProxy && !canPerformActionSelf && !canSelfOverride))
                    return false;

                var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                    .FirstOrDefault()?.UserName;

                // Validate if the leave application status is pending. Only pending leave applications can be withdrawn.
                if (leaveTransaction.LeaveStatus != LeaveStatusConstants.Pending)
                    throw new InvalidOperationException("Only pending leave applications can be withdrawn.");

                if (isProxy && canSelfOverride)
                {
                    var proxyActor = string.IsNullOrWhiteSpace(actorUserName)
                        ? loggedInUserId.ToString()
                        : $"{actorUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyWithdraw by {proxyActor} at {DateTime.UtcNow:O}";
                    leaveTransaction.Remarks = string.IsNullOrWhiteSpace(leaveTransaction.Remarks)
                        ? proxyNote
                        : $"{leaveTransaction.Remarks}\n{proxyNote}";
                }

                leaveTransaction.ActionByUserName = actorUserName;

                // 2. If the leave is not approved, withraw the leave transaction.
                if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Pending)
                {
                    leaveTransaction.LeaveStatus = LeaveStatusConstants.Withdrawn;
                    leaveTransaction.StatusChangedBy = withdrawnBy;
                    leaveTransaction.IsRead = true;
                    leaveTransaction.UpdatedAt = DateTime.UtcNow;
                    leaveTransaction.EditedBy = loggedInUserId;

                    var updatedLeaveTransaction = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);
                    AppLogger.Info($"WithdrawLeave completed for LeaveTransactionId: {LeaveTransactionId}");
                    return true;
                }

                // TODO: 3. Notify the employee about the leave cancellation.
                return false;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in WithdrawLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<LeaveDaysResponse> CalculateLeaveDays(int employeeId, int leaveTypeId, DateOnly fromDate, int fromLeaveDayPart, DateOnly toDate, int? toLeaveDayPart)
        {
            AppLogger.Info($"CalculateLeaveDays started for EmpId: {employeeId}, LeaveTypeId: {leaveTypeId}");
            try
            {
                // Validations
                if (fromDate > toDate)
                    throw new ArgumentException("FromDate cannot be later than ToDate.");
                if (fromLeaveDayPart < LeaveDayPartConstants.FirstHalf || fromLeaveDayPart > LeaveDayPartConstants.FullDay)
                    throw new ArgumentOutOfRangeException(nameof(fromLeaveDayPart), "Invalid FromLeaveDayPart value.");
                if (toLeaveDayPart.HasValue && (toLeaveDayPart < LeaveDayPartConstants.FirstHalf || toLeaveDayPart > LeaveDayPartConstants.FullDay))
                    throw new ArgumentOutOfRangeException(nameof(toLeaveDayPart), "Invalid ToLeaveDayPart value.");
                if (fromDate == toDate && fromLeaveDayPart == LeaveDayPartConstants.FirstHalf && toLeaveDayPart.HasValue && toLeaveDayPart != LeaveDayPartConstants.FirstHalf && toLeaveDayPart != LeaveDayPartConstants.FullDay)
                    throw new ArgumentException("For single day leave with FromLeaveDayPart as FirstHalf, ToLeaveDayPart must be FirstHalf or FullDay.");

                bool isSandwichLeave = false;
                decimal leaveBalance = 0.0m;
                bool isExceedingBalance = false;
                decimal exceedingDays = 0.0m;

                // Get LeaveTypeName
                var leaveTypes = await _leaveTypeService.GetAllLeaveTypesAsync();
                var leaveType = leaveTypes.FirstOrDefault(lt => lt.LeaveTypeId == leaveTypeId) ?? new();

                // Get Employee Details
                var userList = await _userManagementService.GetUserListAsync(userId: employeeId);
                var employeeDetails = userList.FirstOrDefault() ?? throw new Exception("Employee not found.");

                // Get List of Shifts to determine weekly off days
                var pListOfShifts = await _masterService.GetShiftsAsync(employeeDetails.CompanyId);
                var listOfShifts = pListOfShifts?.Items.ToList() ?? [];

                // Get ShiftId for WeekOff
                var shiftWO = (listOfShifts?.FirstOrDefault(s => s.ShiftCode == "WO") ?? null)
                    ?? throw new KeyNotFoundException("WeekOff shift not defined in the system.");

                //  Get AssignShifts for the Employee to determine weekly off days

                var empShifts = await _assignShiftService.GetAssignShiftsAsync(null, null,
                    allowedEmployeeIds: new List<int> { employeeId },
                    fromDate: fromDate,
                    toDate: toDate,
                    pageNumber: 1,
                    pageSize: int.MaxValue
                );

                // Get Holidays for the Company and Branch to determine holidays
                var holidays = await _holidayService.GetHolidays(
                                                     employeeDetails.CompanyId,
                                                     employeeDetails.BranchId ?? 0,
                                                     year: fromDate.Year,
                                                     fromDate: fromDate.ToString("yyyy-MM-dd"),
                                                     toDate: toDate.ToString("yyyy-MM-dd")
                                                 );

                // Get Leave Entitlement for the Employee
                var leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                    empId: employeeId,
                    leaveTypeId: leaveTypeId,
                    year: (short)fromDate.Year);
                var leaveEntitlement = leaveEntitlements.FirstOrDefault();

                if (leaveEntitlement == null)
                {
                    leaveBalance = 0.0m;
                }
                else
                {
                    leaveBalance = await _leaveEntitlementService.GetLeaveBalance(leaveEntitlement);
                }

                // Countings
                var empShiftsData = empShifts.Items.FirstOrDefault();
                var shiftData = empShiftsData?.Shifts ?? null;
                int weekoffDaysCount = 0;
                if (shiftData is not null)
                {
                    weekoffDaysCount = shiftData.Count(s => s.ShiftId == shiftWO.ShiftId);
                }
                var holidayCount = holidays.Count(h => h.Date >= fromDate && h.Date <= toDate);
                var excludedDays = weekoffDaysCount + holidayCount;
                decimal totalCalendarDays = (decimal)((toDate.ToDateTime(TimeOnly.MinValue) - fromDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1);
                decimal totalLeaveDays = 0.0m;

                // If leave is for a single day
                if (fromDate == toDate)
                {
                    if (fromLeaveDayPart == LeaveDayPartConstants.FullDay)
                        totalLeaveDays = 1.0m;
                    else if (fromLeaveDayPart == LeaveDayPartConstants.FirstHalf || fromLeaveDayPart == LeaveDayPartConstants.SecondHalf)
                        totalLeaveDays = 0.5m;

                    // If there are excluded days on a single day leave, total leave days is 0
                    if (excludedDays > 0)
                        totalLeaveDays = 0.0m;
                }
                else
                {
                    // Multiple days
                    decimal days = (decimal)((toDate.ToDateTime(TimeOnly.MinValue) - fromDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1);

                    // Adjust for leave day parts
                    decimal firstDay = (fromLeaveDayPart == LeaveDayPartConstants.FullDay) ? 1.0m : 0.5m;
                    decimal lastDay = 1.0m;
                    if (toLeaveDayPart.HasValue)
                    {
                        if (toLeaveDayPart.Value == LeaveDayPartConstants.FullDay)
                            lastDay = 1.0m;
                        else if (toLeaveDayPart.Value == LeaveDayPartConstants.FirstHalf || toLeaveDayPart.Value == LeaveDayPartConstants.SecondHalf)
                            lastDay = 0.5m;
                    }
                    // Subtract 2 (first and last day) and add their calculated values
                    if (days > 2)
                        totalLeaveDays = (days - 2) + firstDay + lastDay;
                    else
                        totalLeaveDays = firstDay + lastDay;

                    // Subtract excluded days
                    totalLeaveDays -= excludedDays;

                    // If Sandwich Leave is applicable,
                    isSandwichLeave = await IsSandwichLeave(employeeId, leaveTypeId, fromDate, toDate);
                    if (isSandwichLeave)
                    {
                        totalLeaveDays += excludedDays;
                    }
                }

                // Validate that totalLeaveDays is non-negative
                if (totalLeaveDays < 0)
                {
                    throw new InvalidOperationException("Calculated totalLeaveDays cannot be negative. Check input parameters or day part calculations.");
                }

                // Check if the requested leave days exceed the available balance
                if (totalLeaveDays > leaveBalance)
                {
                    isExceedingBalance = true;
                    exceedingDays = totalLeaveDays - leaveBalance;
                }
                else
                {
                    isExceedingBalance = false;
                    exceedingDays = 0.0m;
                }

                AppLogger.Info($"CalculateLeaveDays completed for EmpId: {employeeId}, LeaveTypeId: {leaveTypeId}");
                return new LeaveDaysResponse
                {
                    EmpId = employeeId,
                    EmployeeName = employeeDetails.UserName,
                    LeaveTypeId = leaveTypeId,
                    LeaveTypeName = leaveType?.LeaveTypeName ?? string.Empty,
                    FromDate = fromDate,
                    FromLeaveDayPart = fromLeaveDayPart,
                    FromLeaveDayPartName = LeaveDayPartConstants.ToDisplayText(fromLeaveDayPart),
                    ToDate = toDate,
                    ToLeaveDayPart = toLeaveDayPart,
                    ToLeaveDayPartName = LeaveDayPartConstants.ToDisplayText(toLeaveDayPart),
                    TotalCalendarDays = (decimal)((toDate.ToDateTime(TimeOnly.MinValue) - fromDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1),
                    TotalLeaveDays = totalLeaveDays,
                    IsSandwichLeave = isSandwichLeave,
                    IsExceedingBalance = isExceedingBalance,
                    ExceedingDays = exceedingDays

                };
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CalculateLeaveDays: {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> IsSandwichLeave(int employeeId, int leaveTypeId, DateOnly fromDate, DateOnly toDate)
        {
            AppLogger.Info($"IsSandwichLeave started for EmpId: {employeeId}, LeaveTypeId: {leaveTypeId}");
            try
            {
                // Step 1: Fetch employee details
                var userList = await _userManagementService.GetUserListAsync(userId: employeeId);
                var employeeDetails = userList.FirstOrDefault() ?? throw new Exception("Employee not found.");

                // Step 2: Fetch shifts and week-off shift
                var pListOfShifts = await _masterService.GetShiftsAsync(employeeDetails.CompanyId);
                var listOfShifts = pListOfShifts?.Items.ToList() ?? [];
                var shiftWO = listOfShifts.FirstOrDefault(s => s.ShiftCode == "WO")
                    ?? throw new KeyNotFoundException("WeekOff shift not defined in the system.");

                // Step 3: Fetch holidays for the company/branch in the date range
                var holidays = await _holidayService.GetHolidays(
                    employeeDetails.CompanyId,
                    employeeDetails.BranchId ?? 0,
                    year: fromDate.Year,
                    fromDate: fromDate.ToString("yyyy-MM-dd"),
                    toDate: toDate.ToString("yyyy-MM-dd")
                );

                // Step 4: Fetch leave policy for the leave type
                var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(
                    companyId: employeeDetails.CompanyId,
                    branchId: employeeDetails.BranchId,
                    empTypeId: employeeDetails.EmpTypeId ?? 0
                );
                var leavePolicy = leavePolicies?.FirstOrDefault(lp => lp.LeaveTypeId == leaveTypeId);
                if (leavePolicy == null || !leavePolicy.IsSandwichCheck)
                    return false;

                // Step 5: Fetch all approved leaves for the employee
                var existingLeaves = await _leaveTransactionService.GetLeaveTransactionsByEmployeeIdAsync(employeeId);

                // Step 6: Prepare sets for quick lookup
                var holidayDates = holidays.Select(h => h.Date).ToHashSet();


                //  var empShiftsData = empShiftData.FirstOrDefault();
                var empShiftsData = new AssignShiftResponseDto();
                var weekOffDates = empShiftsData?.Shifts.Where(s => s.ShiftId == shiftWO.ShiftId).Select(s => s.ShiftDate).ToHashSet() ?? [];

                // Step 7: Iterate through the leave period and check for sandwich violation
                for (var date = fromDate; date <= toDate; date = date.AddDays(1))
                {
                    // Check if this working day is covered by an approved leave (including the current leave period)
                    bool isLeaveDay = existingLeaves.Any(leave =>
                        leave.LeaveStatus == LeaveStatusConstants.Approved &&
                        date >= leave.FromDate && date <= leave.ToDate)
                        || (date >= fromDate && date <= toDate);

                    if (!isLeaveDay)
                        return true; // Sandwich rule violated
                }

                AppLogger.Info($"IsSandwichLeave completed for EmpId: {employeeId}, LeaveTypeId: {leaveTypeId}");
                return false;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in IsSandwichLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<LeaveEntitlementDto> ValidateAndCreditCompOff(CompOffMaster compOff, CancellationToken ct)
        {
            AppLogger.Info($"ValidateAndCreditCompOff started for CompOffId: {compOff?.CompOffId}");
            try
            {
                // Fetch employee details using UserId from compOff
                IEnumerable<UserDto>? employeeList = await _userManagementService.GetUserListAsync(userId: compOff.UserId);
                UserDto? employee = employeeList.FirstOrDefault() ?? throw new Exception("Employee not found.");

                // Fetch leave policies including grade filter
                var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(companyId: employee.CompanyId,
                                                                                      branchId: employee.BranchId,
                                                                                      empTypeId: employee.EmpTypeId.Value,
                                                                                      leaveTypeId: null,
                                                                                      gradeId: employee.GradeId);

                if (leavePolicies == null || !leavePolicies.Any())
                {
                    throw new Exception("No leave policy defined for this employee type/grade");
                }

                // Only consider active Comp Off policies whose effective period includes today
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var applicablePolicies = leavePolicies.Where(p => p.IsActive
                                                                    && p.LeaveShortCode == LeaveConstants.LeaveTypeCodeCompOff
                                                                    && (p.EffectiveFrom) <= today
                                                                    && (p.EffectiveTo ?? DateOnly.MaxValue) >= today)
                                                                    .ToList();
                if (!applicablePolicies.Any())
                {
                    throw new Exception("No active leave policies found for this employee at this time.");
                }

                // Assuming only one Comp Off policy applies
                var compOffLeavePolicy = applicablePolicies.First() ?? throw new Exception("No Compensatory Off leave policy defined for this employee type/grade");

                // Fetch the full comp off entity
                var compOffEntity = await _compOffRepository.GetByIdWithUserAsync(compOff.CompOffId, ct) ?? throw new InvalidOperationException("Comp-Off record not found.");

                // Validate if comp off is pending
                var pendingStatusId = await _compOffRepository.GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);
                if (compOffEntity.StatusId != pendingStatusId)
                    return new LeaveEntitlementDto();

                // Get current year's entitlement for comp off
                var currentEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                    empId: employee.UserId,
                    leaveTypeId: compOffLeavePolicy.LeaveTypeId,
                    year: (short)DateTime.UtcNow.Year);

                var currentEntitlement = currentEntitlements.FirstOrDefault();

                if (currentEntitlement != null)
                {
                    // Update existing entitlement
                    currentEntitlement.TotalAllocated += 1;
                    currentEntitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(currentEntitlement);
                    currentEntitlement.EditedBy = 1; // System user ID
                    currentEntitlement.UpdatedAt = DateTime.UtcNow;
                    await _leaveEntitlementService.UpdateLeaveEntitlementAsync(currentEntitlement);
                    return currentEntitlement;
                }
                else
                {
                    // Create new entitlement for comp off
                    var newEntitlement = new LeaveEntitlementDto
                    {
                        EmpId = employee.UserId,
                        EmpTypeId = employee.EmpTypeId ?? 0,
                        LeaveTypeId = compOffLeavePolicy.LeaveTypeId,
                        Year = (short)DateTime.UtcNow.Year,
                        TotalAllocated = 1,
                        TotalUsed = 0.0m,
                        Balance = 1.0m,
                        IsExpired = false,
                        ExpiresOn = null,
                        IsCarryForwardExpired = null,
                        CarryForward = null,
                        CarryForwardExpiry = null,
                        CreatedBy = 1, // System user ID
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    };

                    await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlement);
                    return newEntitlement;
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ValidateAndCreditCompOff: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<BulkLeaveActionResponse> BulkLeaveAction(List<long> LeaveTransactionIds, int status, int approvedBy)
        {
            AppLogger.Info($"BulkLeaveAction started for status: {status}, approvedBy: {approvedBy}");
            var response = new BulkLeaveActionResponse();
            var loggedInUserId = _user.UserIdInt();

            // Pre-check permissions once to avoid wasting work on each item.
            var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApprover);
            var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.LeaveManagement.LeaveActionApproverOverride);

            if (!canApprove && !canOverride)
            {
                response.Success = false;
                response.Message = "User does not have permission to perform bulk leave actions.";
                AppLogger.Warn($"BulkLeaveAction aborted: {response.Message}");
                return response;
            }

            if (approvedBy != loggedInUserId && !canOverride)
            {
                response.Success = false;
                response.Message = "Bulk action requires proxy/override permission to act on behalf of another user.";
                AppLogger.Warn($"BulkLeaveAction aborted: {response.Message}");
                return response;
            }
            foreach (var leaveTransactionId in LeaveTransactionIds)
            {
                try
                {
                    bool result;
                    if (status == LeaveStatusConstants.Approved)
                    {
                        result = await ApproveLeave(leaveTransactionId, approvedBy);
                    }
                    else if (status == LeaveStatusConstants.Rejected)
                    {
                        result = await RejectLeave(leaveTransactionId, approvedBy);
                    }
                    else
                    {
                        result = false;
                    }

                    if (result)
                    {
                        response.ProcessedIds.Add(leaveTransactionId);
                    }
                    else
                    {
                        response.FailedIds.Add(leaveTransactionId);
                    }
                }
                catch (Exception ex)
                {
                    // Continue processing remaining items even if one fails.
                    AppLogger.Error($"Error processing leave transaction {leaveTransactionId}: {ex.Message}", ex);
                    response.FailedIds.Add(leaveTransactionId);
                    response.Message = (response.Message ?? string.Empty) + $"Id={leaveTransactionId}: {ex.Message}; ";
                }
            }
            response.Success = response.FailedIds.Count == 0;
            AppLogger.Info($"BulkLeaveAction completed for status: {status}, approvedBy: {approvedBy}. processed={response.ProcessedIds.Count}, failed={response.FailedIds.Count}");
            return response;
        }

        /// <summary>
        /// Calculates pro-rata leave allocation based on employee's joining date and policy effective dates.
        /// </summary>
        /// <param name="policy">Leave policy containing yearly limit and monthly credit settings</param>
        /// <param name="joiningDate">Employee's joining date (if available)</param>
        /// <param name="year">Year for which leave is being credited</param>
        /// <returns>Pro-rata calculation result with allocated leave amount and calculation details</returns>
        private ProRataLeaveResult CalculateProRataLeaveAllocation(LeavePolicyDto policy, DateOnly? joiningDate, int year)
        {
            AppLogger.Info($"CalculateProRataLeaveAllocation started for LeaveType: {policy.LeaveTypeId}, Year: {year}");

            try
            {
                var currentDate = DateTime.UtcNow;
                var currentDateOnly = DateOnly.FromDateTime(currentDate);
                var yearStart = new DateOnly(year, 1, 1);
                var yearEnd = new DateOnly(year, 12, 31);

                // Determine the calculation start date (whichever is later)
                DateOnly calculationStartDate = yearStart;

                // Consider policy effective from date
                if (policy.EffectiveFrom > calculationStartDate)
                {
                    calculationStartDate = policy.EffectiveFrom;
                }

                // Consider employee joining date (only if in the current year)
                if (joiningDate.HasValue && joiningDate.Value.Year == year && joiningDate.Value > calculationStartDate)
                {
                    calculationStartDate = joiningDate.Value;
                }

                // Ensure calculation start date is not in the future
                if (calculationStartDate > currentDateOnly)
                {
                    calculationStartDate = currentDateOnly;
                }

                // Determine the calculation end date (whichever is earlier)
                DateOnly calculationEndDate = yearEnd;

                // Consider policy effective to date
                if (policy.EffectiveTo.HasValue && policy.EffectiveTo.Value < calculationEndDate)
                {
                    calculationEndDate = policy.EffectiveTo.Value;
                }

                // Calculate the number of months for pro-rata
                int startMonth = calculationStartDate.Month;
                int startYear = calculationStartDate.Year;

                // For monthly accrual policies, we need to calculate completed months up to current month
                // For other policies, we can allocate for the full period
                DateOnly effectiveEndDate = calculationEndDate;

                // For monthly credit (accrual) policies, only credit up to current month, not the full year
                if (policy.IsMonthlyCredit && policy.MonthlyCredit.HasValue)
                {
                    // Use current date as the end date for monthly accrual calculation
                    // This ensures we only credit leaves that have accrued so far
                    if (currentDateOnly < calculationEndDate)
                    {
                        effectiveEndDate = currentDateOnly;
                    }
                }

                int endMonth = effectiveEndDate.Month;
                int endYear = effectiveEndDate.Year;

                // Calculate total months considering the year difference
                int totalMonths = ((endYear - startYear) * 12) + (endMonth - startMonth) + 1;

                // Ensure at least 1 month
                if (totalMonths < 1)
                {
                    totalMonths = 1;
                }

                // Ensure not more than 12 months
                if (totalMonths > 12)
                {
                    totalMonths = 12;
                }

                decimal totalAllocated;

                if (policy.IsMonthlyCredit && policy.MonthlyCredit.HasValue)
                {
                    // For monthly accrual policies, credit only the months that have completed/accrued
                    // Example: In January, credit 1 day; In February, total would be 2 days, etc.
                    totalAllocated = policy.MonthlyCredit.Value * totalMonths;

                    // Ensure it doesn't exceed yearly limit
                    if (totalAllocated > policy.YearlyLeaveLimit)
                    {
                        totalAllocated = policy.YearlyLeaveLimit;
                    }
                }
                else
                {
                    // For non-monthly credit policies, calculate pro-rata based on months
                    totalAllocated = (policy.YearlyLeaveLimit / 12m) * totalMonths;
                }

                // Round to nearest half or whole decimal
                totalAllocated = Math.Round(totalAllocated * 2, MidpointRounding.AwayFromZero) / 2;

                AppLogger.Info($"CalculateProRataLeaveAllocation completed: StartDate={calculationStartDate:yyyy-MM-dd}, " +
                              $"EndDate={calculationEndDate:yyyy-MM-dd}, Months={totalMonths}, Allocated={totalAllocated}");

                return new ProRataLeaveResult
                {
                    TotalAllocated = totalAllocated,
                    CalculationStartDate = calculationStartDate,
                    CalculationEndDate = calculationEndDate,
                    MonthsConsidered = totalMonths,
                    IsProRated = totalMonths < 12 || calculationStartDate != yearStart
                };
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CalculateProRataLeaveAllocation: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Internal class to hold pro-rata leave calculation results
        /// </summary>
        private class ProRataLeaveResult
        {
            public decimal TotalAllocated { get; set; }
            public DateOnly CalculationStartDate { get; set; }
            public DateOnly CalculationEndDate { get; set; }
            public int MonthsConsidered { get; set; }
            public bool IsProRated { get; set; }
        }
        /// <summary>
        /// Private method for triggering recalculation of attendance records if required.
        /// </summary>
        private async Task RecalculateAttendanceIfRequiredAsync(
        long leaveTransactionId,
        int empId,
        DateOnly fromDate,
        DateOnly toDate)
        {
            try
            {
                AppLogger.Info(
                    $"[LEAVE][RecalcTrigger] Txn={leaveTransactionId} User={empId} " +
                    $"Range={fromDate} → {toDate}");

                await _attendancePunchService.RecalculateAttendanceAsync(
                    empId,
                    fromDate,
                    toDate,
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                // ❗ Never block leave workflow
                AppLogger.Error(
                    $"[LEAVE][RecalcFailed] Txn={leaveTransactionId} User={empId}", ex);
            }
        }

        public async Task<BulkLeaveActionResponse> BulkCreditEmployeeLeaveByCompanyAsync(Guid companyId, int createdBy, CancellationToken ct)
        {
            AppLogger.Info($"[LEAVE][BulkCreditCompany] Started. companyId={companyId}, createdBy={createdBy}");

            var response = new BulkLeaveActionResponse();
            if (companyId == Guid.Empty)
                return response;
            if (createdBy <= 0)
                return response;

            var users = await _userManagementService.GetUserListAsync(companyId: companyId, IsActive: true, ct: ct);
            foreach (var emp in users)
            {
                if (ct.IsCancellationRequested)
                    break;

                if (!(emp.IsActive ?? false) || emp.UserId <= 0)
                    continue;

                try
                {
                    await CreditEmployeeLeave(new CreditLeaveRequest { EmpId = emp.UserId }, createdBy);
                    response.ProcessedIds.Add(emp.UserId);
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[LEAVE][BulkCreditCompany] Failed for empId={emp.UserId}. {ex.Message}", ex);
                    response.FailedIds.Add(emp.UserId);
                }
            }

            AppLogger.Info($"[LEAVE][BulkCreditCompany] Completed. companyId={companyId}, processed={response.ProcessedIds.Count}, failed={response.FailedIds.Count}");
            return response;
        }
    }
}