using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Application.Interfaces.HolidayService;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Masters;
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

        public LeaveManagerService(IUserManagementService userManagementService, ILeavePolicyService leavePolicyService, ILeaveEntitlementService leaveEntitlementService,
            ILeaveTransactionService leaveTransactionService, ILeaveEmailService leaveEmailService, IMaritalDataService maritalDataService,
            ILeaveTypeService leaveTypeService, IAssignShiftService assignShiftService, IHolidayService holidayService,
            IMasterService masterService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions,
            IMaritalStatusMasterService maritalStatusMasterService, ICompOffRepository compOffRepository,
            ILeaveNotificationService leaveNotificationService)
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
                        TotalAllocated = policy.YearlyLeaveLimit,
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
                var leaveDocumentUrl = string.Empty;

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
                    Remarks = applyLeaveRequest.Remarks,
                    LeaveStatus = LeaveStatusConstants.Pending,
                    EmergencyContact = applyLeaveRequest.EmergencyContact,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsMedicalLeave = applyLeaveRequest.IsMedicalLeave,
                    LeaveDocument = leaveDocumentUrl
                };

                var createdLeaveTransaction = await _leaveTransactionService.CreateLeaveTransactionAsync(leaveTransaction);

                // 4. Return success or failure status.
                var result = new LeaveValidationResult
                {
                    CanApply = true,
                    Success = true,
                    Data = createdLeaveTransaction
                };

                await _leaveNotificationService.NotifyLeaveApplicationReview(createdLeaveTransaction);
                await _leaveEmailService.SendForApproval(createdLeaveTransaction);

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

                var canPerformActionSelf = await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveActionSelf, new CancellationToken());

                if (!canPerformActionSelf)
                {
                    return LeaveValidationResult.Invalid("You do not have permission to apply for leave.");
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

                // Check if employee type has associated leave policies
                if (leavePolicies == null || !leavePolicies.Any())
                    return LeaveValidationResult.Invalid("Leave type not applicable for this employee.");

                // Ensure we found a policy for the specific leave type that is effective for the requested dates
                if (leavePolicy == null)
                    return LeaveValidationResult.Invalid("Leave type not applicable for this employee or not effective for requested dates.");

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
                var backwardLimitDate = currentDate.AddDays(-60);
                var forwardLimitDate = currentDate.AddDays(180);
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

                bool canViewSelf = await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveViewSelf);
                bool canViewTeam = await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveViewTeam);
                bool canViewCompany = await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveViewCompany);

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

        public async Task<bool> ApproveLeave(long LeaveTransactionId, int approvedBy)
        {
            AppLogger.Info($"ApproveLeave started for LeaveTransactionId: {LeaveTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();
                var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

                var leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(LeaveTransactionId);
                if (leaveTransaction == null)
                    throw new ArgumentException("Cannot approve leave request. Leave transaction not found.");

                // Check Permission
                if (!await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveActionApprover))
                    throw new ArgumentException("Cannot approve leave request. User does not have permission.");

                // Check is Reporting Manager
                var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(loggedInUserId, new());
                if (!reportingTeamUserIds.Contains(leaveTransaction.EmpId))
                    throw new ArgumentException("Cannot approve leave request. User is not a reporting manager.");

                // Validate the leave application exists and is pending approval.
                if (leaveTransaction.LeaveStatus != LeaveStatusConstants.Pending)
                    throw new ArgumentException("Cannot approve leave request. Leave already approved.");

                // Validate Leave application Backward and Forward dates
                // Backward leave requests are allowed only up to 60 days from the current date.
                // Forward leave requests are allowed only up to 180 days from the current date.
                var backwardLimitDate = currentDate.AddDays(-60);
                var forwardLimitDate = currentDate.AddDays(180);
                if (leaveTransaction.FromDate < backwardLimitDate)
                {
                    throw new ArgumentException("Leave cannot be approved for dates earlier than 60 days from today.");
                }
                if (leaveTransaction.FromDate > forwardLimitDate)
                {
                    throw new ArgumentException("Leave cannot be approved for dates beyond 180 days from today.");
                }

                // Get LOP Leave Type Id
                var leaveTypes = await _leaveTypeService.GetAllLeaveTypesAsync();
                var lopLeaveTypeId = leaveTypes.FirstOrDefault(lt => lt.ShortCode == LeaveConstants.LeaveTypeCodeLossOfPay)?.LeaveTypeId ?? 0;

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
                        leaveTransaction.StatusChangedBy = loggedInUserId;
                        leaveTransaction.UpdatedAt = DateTime.UtcNow;

                        leaveTransaction.EditedBy = loggedInUserId;

                        var updatedLeaveTransactionLop = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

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
                        leaveTransaction.StatusChangedBy = loggedInUserId;
                        leaveTransaction.UpdatedAt = DateTime.UtcNow;
                        leaveTransaction.EditedBy = loggedInUserId;
                        leaveTransaction.IsRead = true;

                        var updatedLeaveTransactionReqLeave = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);
                        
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
                            lopTransaction.StatusChangedBy = loggedInUserId;
                            lopTransaction.UpdatedAt = DateTime.UtcNow;
                            lopTransaction.EditedBy = loggedInUserId;

                            var updatedLeaveTransactionReqPlusLop = await _leaveTransactionService.UpdateLeaveTransactionAsync(lopTransaction);

                            // Notify the employee on the leave application approval. ( LOP )
                            await _leaveNotificationService.NotifyLeaveApplicationResponse(updatedLeaveTransactionReqPlusLop);
                            await _leaveEmailService.SendLeaveResponse(updatedLeaveTransactionReqPlusLop);
                        }
                    }

                    // Get employee details
                    var employeeDetails = (await _userManagementService.GetUserListAsync(userId: leaveTransaction.EmpId)).FirstOrDefault();
                    if (employeeDetails == null) return false;

                    // Get manager details
                    var managerDetails = (await _userManagementService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
                    if (managerDetails == null) return false;

                    // Notify the employee on the leave application approval.
                    await _leaveNotificationService.NotifyLeaveApplicationResponse(updatedLeaveTransaction);
                    await _leaveEmailService.SendLeaveResponse(updatedLeaveTransaction);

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
                    leaveTransaction.StatusChangedBy = loggedInUserId;
                    leaveTransaction.UpdatedAt = DateTime.UtcNow;
                    leaveTransaction.EditedBy = loggedInUserId;
                    leaveTransaction.IsRead = true; 
                    var updatedLeaveTransaction = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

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

        public async Task<bool> RejectLeave(long leaveTransactionId, int rejectedBy)
        {
            AppLogger.Info($"RejectLeave started for LeaveTransactionId: {leaveTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();

                var leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(leaveTransactionId);
                if (leaveTransaction == null)
                    return false;

                // Check Permission
                var canApprove = await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveActionApprover);
                if (!canApprove)
                {
                    return false;
                }

                // Check is Reporting Manager
                var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(loggedInUserId, new());

                if (!reportingTeamUserIds.Contains(leaveTransaction.EmpId))
                {
                    return false;
                }

                if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Pending)
                {
                    leaveTransaction.LeaveStatus = LeaveStatusConstants.Rejected;
                    leaveTransaction.StatusChangedBy = rejectedBy;
                    leaveTransaction.IsRead = true;
                    var updatedLeaveTransaction = await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

                    // Notify the employee on the leave application rejection.
                    await _leaveNotificationService.NotifyLeaveApplicationResponse(updatedLeaveTransaction);
                    await _leaveEmailService.SendLeaveResponse(updatedLeaveTransaction);

                    AppLogger.Info($"RejectLeave completed for LeaveTransactionId: {leaveTransactionId}");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in RejectLeave: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> RevokeLeave(long LeaveTransactionId, int cancelledBy)
        {
            AppLogger.Info($"RevokeLeave started for LeaveTransactionId: {LeaveTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();

                // 1. Validate the leave application exists and is pending approval.
                LeaveTransactionDto? leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(LeaveTransactionId);
                if (leaveTransaction == null)
                    return false;

                // Check Permission
                var canPerformActionSelf = await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveActionSelf, new CancellationToken());
                var canPerformActionApprover = await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveActionApprover, new CancellationToken());

                if (!canPerformActionSelf && !canPerformActionApprover)
                {
                    return false;
                }

                // 2. If the leave is approved, Revokes the leave transaction.
                if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Approved)
                {
                    leaveTransaction.LeaveStatus = LeaveStatusConstants.Revoked;
                    leaveTransaction.StatusChangedBy = cancelledBy;
                    leaveTransaction.IsRead = true;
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
                    return false;

                // Check Permission
                var canPerformActionSelf = await _user.HasPermissionAsync(loggedInUserId, _permissions.LeaveManagement.LeaveActionSelf, new CancellationToken());

                if (!canPerformActionSelf)
                {
                    return false;
                }

                // 2. If the leave is not approved, withraw the leave transaction.
                if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Pending)
                {
                    leaveTransaction.LeaveStatus = LeaveStatusConstants.Withdrawn;
                    leaveTransaction.StatusChangedBy = withdrawnBy;
                    leaveTransaction.IsRead = true;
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

        /// <inheritdoc/>
        public async Task ProcessMonthlyCreditsAsync(int year, short month, CancellationToken cancellationToken)
        {
            AppLogger.Info($"Starting monthly leave credit processing for {month}/{year}");
            if (cancellationToken.IsCancellationRequested)
                return;

            try
            {
                // Get all active employees
                var employees = await _userManagementService.GetUserListAsync(ct: cancellationToken);
                if (!employees.Any())
                    return;

                // Filter only active employees and has employee type
                employees = [.. employees.Where(e => e.IsActive == true && e.EmpTypeId.HasValue)];

                int processedCount = 0;

                foreach (var employee in employees)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    // Skip employees without an employee type
                    if (!employee.EmpTypeId.HasValue)
                        continue;

                    // Get leave policies for this employee type
                    var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(companyId: employee.CompanyId, branchId: employee.BranchId, empTypeId: employee.EmpTypeId.Value);
                    if (leavePolicies == null || !leavePolicies.Any())
                        continue;

                    // Get current year entitlements for this employee
                    var currentEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                        empId: employee.UserId,
                        year: (short)year);

                    bool employeeUpdated = false;

                    // JOB1: Process each leave policy that has monthly credit
                    foreach (var policy in leavePolicies.Where(p => p.IsMonthlyCredit && p.MonthlyCredit > 0))
                    {
                        // Find the entitlement for this leave type
                        var entitlement = currentEntitlements.FirstOrDefault(e =>
                            e.LeaveTypeId == policy.LeaveTypeId &&
                            e.Year == (short)year);

                        // Check if the credit for this month has already been applied
                        if (entitlement?.LastCreditedMonth >= month && entitlement.Year == (short)year)
                        {
                            // Already credited for this month, skip
                            continue;
                        }

                        if (entitlement == null)
                        {
                            // Create new entitlement if none exists for this year
                            entitlement = new LeaveEntitlementDto
                            {
                                EmpId = employee.UserId,
                                EmpTypeId = employee.EmpTypeId ?? 0,
                                LeaveTypeId = policy.LeaveTypeId,
                                Year = (short)year,
                                TotalAllocated = policy.YearlyLeaveLimit,
                                MonthAllocation = policy.MonthlyCredit,
                                LastCreditedMonth = month,
                                TotalUsed = 0.0m,
                                Balance = policy.YearlyLeaveLimit + (policy.MonthlyCredit ?? 0.0m) - 0.0m,
                                IsExpired = false,
                                ExpiresOn = null,
                                IsCarryForwardExpired = null,
                                CarryForward = null,
                                CarryForwardExpiry = null,
                                CreatedBy = 1,
                                CreatedAt = DateTime.UtcNow,
                                IsActive = true
                            };

                            await _leaveEntitlementService.CreateLeaveEntitlementAsync(entitlement);
                            employeeUpdated = true;
                        }
                        else
                        {
                            // Update existing entitlement
                            entitlement.LastCreditedMonth = month;
                            entitlement.MonthAllocation += policy.MonthlyCredit ?? 0.0m;
                            entitlement.LastCreditedMonth = month;
                            entitlement.EditedBy = 1; // System user ID
                            entitlement.UpdatedAt = DateTime.UtcNow;
                            entitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(entitlement);

                            await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);
                            employeeUpdated = true;
                        }

                        if (employeeUpdated)
                            processedCount++;
                    }

                    AppLogger.Info($"Completed monthly leave credit processing for {month}/{year}. Updated {processedCount} employees.");
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ProcessMonthlyCreditsAsync: {ex.Message}", ex);
            }
        }

        /// <inheritdoc/>
        public async Task ProcessMonthlyCarryForwardAsync(int year, short month, CancellationToken cancellationToken)
        {
            AppLogger.Info($"ProcessMonthlyCarryForwardAsync started for {month}/{year}");
            if (cancellationToken.IsCancellationRequested)
                return;

            try
            {
                // Get all active employees
                var employees = await _userManagementService.GetUserListAsync(IsActive: true, ct: cancellationToken);
                if (!employees.Any())
                    return;

                foreach (var employee in employees)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    // Skip employees without an employee type
                    if (!employee.EmpTypeId.HasValue)
                        continue;

                    // Get leave policies for this employee type
                    var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(companyId: employee.CompanyId, branchId: employee.BranchId, empTypeId: employee.EmpTypeId.Value);
                    if (leavePolicies == null || !leavePolicies.Any())
                        continue;

                    // Process each leave policy that has monthly carry forward
                    foreach (var policy in leavePolicies.Where(p => p.CarryForwardType == LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_Monthly)))
                    {
                        // Get entitlements from previous month
                        int prevYear = year;
                        int prevMonth = month - 1;

                        if (prevMonth <= 0)
                        {
                            prevMonth = 12;
                            prevYear--;
                        }

                        // Check if there's an expiring leave balance
                        var expiringEntitlements = await _leaveEntitlementService.GetExpiringLeaveEntitlementsAsync(
                            empId: employee.UserId,
                            leaveTypeId: policy.LeaveTypeId,
                            expiryYear: prevYear,
                            expiryMonth: prevMonth);

                        if (expiringEntitlements != null && expiringEntitlements.Any())
                        {
                            foreach (var expiring in expiringEntitlements)
                            {
                                // Calculate unused leave that can be carried forward
                                decimal unusedLeave = Math.Max(0, expiring.TotalAllocated - expiring.TotalUsed);

                                // If there's leave to carry forward
                                if (unusedLeave > 0)
                                {
                                    // Get current year's entitlement
                                    var currentEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                                        empId: employee.UserId,
                                        leaveTypeId: policy.LeaveTypeId,
                                        year: (short)year);

                                    var currentEntitlement = currentEntitlements.FirstOrDefault();

                                    if (currentEntitlement != null)
                                    {
                                        // Add carried forward amount to current year's allocation
                                        currentEntitlement.TotalAllocated += unusedLeave;
                                        currentEntitlement.EditedBy = 1; // System user ID
                                        currentEntitlement.UpdatedAt = DateTime.UtcNow;
                                        currentEntitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(currentEntitlement);
                                        await _leaveEntitlementService.UpdateLeaveEntitlementAsync(currentEntitlement);
                                    }
                                    else
                                    {
                                        // Create new entitlement for current year if none exists
                                        var newEntitlement = new LeaveEntitlementDto
                                        {
                                            EmpId = employee.UserId,
                                            EmpTypeId = employee.EmpTypeId.Value,
                                            LeaveTypeId = policy.LeaveTypeId,
                                            Year = (short)year,
                                            TotalAllocated = unusedLeave,
                                            TotalUsed = 0,
                                            CreatedBy = 1, // System user ID
                                            CreatedAt = DateTime.UtcNow,
                                            IsActive = true
                                        };

                                        await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlement);
                                    }

                                    // Mark previous month's entitlement as processed for carry forward
                                    // expiring.IsCarryForwardProcessed = true;
                                    expiring.EditedBy = 1; // System user ID
                                    expiring.UpdatedAt = DateTime.UtcNow;

                                    await _leaveEntitlementService.UpdateLeaveEntitlementAsync(expiring);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ProcessMonthlyCarryForwardAsync: {ex.Message}", ex);
            }
        }

        /// <inheritdoc/>
        public async Task ProcessYearlyCarryForwardAsync(int year, CancellationToken cancellationToken)
        {
            AppLogger.Info($"ProcessYearlyCarryForwardAsync started for {year}");
            if (cancellationToken.IsCancellationRequested)
                return;

            try
            {
                int previousYear = year - 1;

                // Get all active employees
                var employees = await _userManagementService.GetUserListAsync(IsActive: true, ct: cancellationToken);
                if (!employees.Any())
                    return;

                foreach (var employee in employees)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    // Skip employees without an employee type
                    if (!employee.EmpTypeId.HasValue)
                        continue;

                    // Get leave policies for this employee type
                    var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(companyId: employee.CompanyId, branchId: employee.BranchId, empTypeId: employee.EmpTypeId.Value);
                    if (leavePolicies == null || !leavePolicies.Any())
                        continue;

                    // Process each leave policy that allows yearly carry forward
                    foreach (var policy in leavePolicies.Where(p => p.CarryForwardType == LeaveConstants.CarryForward_Yearly.ToString()))
                    {
                        // Get previous year's entitlement
                        var previousEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                            empId: employee.UserId,
                            leaveTypeId: policy.LeaveTypeId,
                            year: (short)previousYear);

                        var previousEntitlement = previousEntitlements.FirstOrDefault();

                        // If there's a previous year entitlement with unused leave
                        if (previousEntitlement != null && !previousEntitlement.IsActive)
                        {
                            // Calculate unused leave that can be carried forward
                            decimal unusedLeave = Math.Max(0, previousEntitlement.TotalAllocated - previousEntitlement.TotalUsed);

                            // If there's leave to carry forward
                            if (unusedLeave > 0)
                            {
                                // Get current year's entitlement
                                var currentEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                                    empId: employee.UserId,
                                    leaveTypeId: policy.LeaveTypeId,
                                    year: (short)year);

                                var currentEntitlement = currentEntitlements.FirstOrDefault();

                                if (currentEntitlement != null)
                                {
                                    // Add carried forward amount to current year's allocation
                                    currentEntitlement.CarryForward += unusedLeave; // Carry Forward field
                                    if (policy.CarryForwardExpiry.HasValue)
                                    {
                                        currentEntitlement.CarryForwardExpiry = DateTime.UtcNow.AddDays((double)policy.CarryForwardExpiry.Value);
                                    }
                                    currentEntitlement.EditedBy = 1; // System user ID
                                    currentEntitlement.UpdatedAt = DateTime.UtcNow;

                                    await _leaveEntitlementService.UpdateLeaveEntitlementAsync(currentEntitlement);
                                }
                                else
                                {
                                    // Create new entitlement for current year if none exists
                                    var newEntitlement = new LeaveEntitlementDto
                                    {
                                        EmpId = employee.UserId,
                                        EmpTypeId = employee.EmpTypeId.Value,
                                        LeaveTypeId = policy.LeaveTypeId,
                                        Year = (short)year,
                                        TotalAllocated = unusedLeave,
                                        CarryForward = unusedLeave,
                                        TotalUsed = 0,
                                        CreatedBy = 1, // System user ID
                                        CreatedAt = DateTime.UtcNow,
                                        IsActive = true
                                    };

                                    await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlement);
                                }

                                // Mark previous year's entitlement as processed
                                previousEntitlement.Year = (short)DateTime.UtcNow.Year;
                                previousEntitlement.EditedBy = 1; // System user ID
                                previousEntitlement.UpdatedAt = DateTime.UtcNow;
                                previousEntitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(previousEntitlement);
                                await _leaveEntitlementService.UpdateLeaveEntitlementAsync(previousEntitlement);
                            }
                        }
                    }
                }

                AppLogger.Info($"ProcessYearlyCarryForwardAsync completed for {year}");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ProcessYearlyCarryForwardAsync: {ex.Message}", ex);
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

                // Get AssignShifts for the Employee to determine weekly off days
                //var (empShiftData, TotalCount) = await _assignShiftService.GetAssignShifts(
                //    employeeId: employeeId,
                //    fromDate: fromDate,
                //    toDate: toDate
                //);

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

                // Countings
                // var empShiftsData = empShiftData.FirstOrDefault();
                var empShiftsData = new AssignShiftResponseDto();
                var weekoffDaysCount = empShiftsData?.Shifts.Count(s => s.ShiftId == shiftWO.ShiftId) ?? 0;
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
                }
                else
                {
                    // Multiple days
                    decimal days = (decimal)((toDate.ToDateTime(TimeOnly.MinValue) - fromDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1);

                    // Subtract excluded days
                    days -= excludedDays;

                    // If Sandwich Leave is applicable,
                    isSandwichLeave = await IsSandwichLeave(employeeId, leaveTypeId, fromDate, toDate);
                    if (isSandwichLeave)
                        days = totalCalendarDays;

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
                }

                // Fetch the leave balance once (handle null entitlement as 0 balance)
                if (leaveEntitlement != null)
                {
                    leaveBalance = await _leaveEntitlementService.GetLeaveBalance(leaveEntitlement);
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

                // Step 3: Fetch assigned shifts for the employee in the date range
                //var (empShiftData, _) = await _assignShiftService.GetAssignShifts(
                //    employeeId: employeeId,
                //    fromDate: fromDate,
                //    toDate: toDate
                //);

                // Step 4: Fetch holidays for the company/branch in the date range
                var holidays = await _holidayService.GetHolidays(
                    employeeDetails.CompanyId,
                    employeeDetails.BranchId ?? 0,
                    year: fromDate.Year,
                    fromDate: fromDate.ToString("yyyy-MM-dd"),
                    toDate: toDate.ToString("yyyy-MM-dd")
                );

                // Step 5: Fetch leave policy for the leave type
                var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(
                    companyId: employeeDetails.CompanyId,
                    branchId: employeeDetails.BranchId,
                    empTypeId: employeeDetails.EmpTypeId ?? 0
                );
                var leavePolicy = leavePolicies?.FirstOrDefault(lp => lp.LeaveTypeId == leaveTypeId);
                if (leavePolicy == null || !leavePolicy.IsSandwichCheck)
                    return false;

                // Step 6: Fetch all approved leaves for the employee
                var existingLeaves = await _leaveTransactionService.GetLeaveTransactionsByEmployeeIdAsync(employeeId);

                // Step 7: Prepare sets for quick lookup
                var holidayDates = holidays.Select(h => h.Date).ToHashSet();


                //  var empShiftsData = empShiftData.FirstOrDefault();
                var empShiftsData = new AssignShiftResponseDto();
                var weekOffDates = empShiftsData?.Shifts.Where(s => s.ShiftId == shiftWO.ShiftId).Select(s => s.ShiftDate).ToHashSet() ?? [];

                // Step 8: Iterate through the leave period and check for sandwich violation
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

                // Check if employee has comp off leave policy
                IEnumerable<LeavePolicyDto>? leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(companyId: employee.CompanyId, branchId: employee.BranchId, empTypeId: employee.EmpTypeId ?? 0);
                LeavePolicyDto? leavePolicy = leavePolicies?.FirstOrDefault(lp => lp.LeaveShortCode == LeaveConstants.LeaveTypeCodeCompOff);
                if (leavePolicy == null)
                    throw new ArgumentException("Compensatory Off leave policy not defined for the employee.");

                // Fetch the full comp off entity
                var compOffEntity = await _compOffRepository.GetByIdWithUserAsync(compOff.CompOffId, ct) ?? throw new InvalidOperationException("Comp-Off record not found.");

                // Validate if comp off is pending
                var pendingStatusId = await _compOffRepository.GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);
                if (compOffEntity.StatusId != pendingStatusId)
                    return new LeaveEntitlementDto();

                // Get current year's entitlement for comp off
                var currentEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                    empId: employee.UserId,
                    leaveTypeId: leavePolicy.LeaveTypeId,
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
                        LeaveTypeId = leavePolicy.LeaveTypeId,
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
                    AppLogger.Error($"Error processing leave transaction {leaveTransactionId}: {ex.Message}", ex);
                    response.FailedIds.Add(leaveTransactionId);
                }
            }
            AppLogger.Info($"BulkLeaveAction completed for status: {status}, approvedBy: {approvedBy}");
            return response;
        }
    }
}