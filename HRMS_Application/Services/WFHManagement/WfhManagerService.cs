using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.HolidayService;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.Shared;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.Extensions.Options;

namespace HRMS_Application.Services.WFHManagement
{
    /// <inheritdoc />
    public class WfhManagerService : IWfhManagerService
    {
        private readonly IUserManagementService _userManagementService;
        private readonly IWfhTransactionService _wfhTransactionService;
        private readonly IAssignShiftService _assignShiftService;
        private readonly IHolidayService _holidayService;
        private readonly CurrentUserAccessor _user;
        private readonly IWfhEmailService _wfhEmailService;
        private readonly INotificationService _notificationService;
        private readonly IWfhNotificationService _wfhNotificationService;
        private readonly IWfhPolicyService _wfhPolicyService;
        private readonly IWfhBalanceService _wfhBalanceService;
        private readonly IConflictResolutionService _conflictResolutionService;
        private readonly IEmployeeGradeService _employeeGradeService;
        private readonly IEmployeeTypeService _employeeTypeService;
        private readonly IAttendancePunchService _attendancePunchService;
        private const int BackwardWfhDaysLimit = -60;
        private const int ForwardWfhDaysLimit = 180;

        public WfhManagerService(
            IUserManagementService userManagementService,
            IWfhTransactionService wfhTransactionService,
            IAssignShiftService assignShiftService,
            IHolidayService holidayService,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissions,
            IWfhEmailService wfhEmailService,
            INotificationService notificationService,
            IWfhNotificationService wfhNotificationService,
            IWfhPolicyService wfhPolicyService,
            IWfhBalanceService wfhBalanceService,
            IConflictResolutionService conflictResolutionService,
            IEmployeeGradeService employeeGradeService,
            IEmployeeTypeService employeeTypeService,
            IAttendancePunchService attendancePunchService)
        {
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
            _wfhTransactionService = wfhTransactionService ?? throw new ArgumentNullException(nameof(wfhTransactionService));
            _assignShiftService = assignShiftService ?? throw new ArgumentNullException(nameof(assignShiftService));
            _holidayService = holidayService ?? throw new ArgumentNullException(nameof(holidayService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _wfhEmailService = wfhEmailService ?? throw new ArgumentNullException(nameof(wfhEmailService));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
            _wfhNotificationService = wfhNotificationService ?? throw new ArgumentNullException(nameof(wfhNotificationService));
            _wfhPolicyService = wfhPolicyService ?? throw new ArgumentNullException(nameof(wfhPolicyService));
            _wfhBalanceService = wfhBalanceService;
            _conflictResolutionService = conflictResolutionService ?? throw new ArgumentNullException(nameof(conflictResolutionService));
            _employeeGradeService = employeeGradeService ?? throw new ArgumentNullException(nameof(employeeGradeService));
            _employeeTypeService = employeeTypeService ?? throw new ArgumentNullException(nameof(employeeTypeService));
            _attendancePunchService = attendancePunchService ?? throw new ArgumentNullException(nameof(attendancePunchService));
        }

        public async Task<LeaveValidationResult> ApplyWfh(ApplyWfhRequest applyWfhRequest, int userId)
        {
            AppLogger.Info($"ApplyWfh started for EmpId: {userId}");
            try
            {
                ArgumentNullException.ThrowIfNull(applyWfhRequest, nameof(applyWfhRequest));

                var loggedInUserId = _user.UserIdInt();
                var isProxy = userId != loggedInUserId;

                var canApplySelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionSelf);
                if (!canApplySelf)
                    return LeaveValidationResult.Invalid("You do not have permission to apply for WFH.");

                if (isProxy)
                {
                    var canSelfOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionSelfOverride);
                    if (!canSelfOverride)
                        return LeaveValidationResult.Invalid("You do not have permission to apply WFH on behalf of other employees.");
                }

                var defaultTransactionStatus = LeaveStatusConstants.Pending;
                var currentYear = (short)DateTime.UtcNow.Year;
                var createdWfhTransactionDto = new WfhTransactionDto();

                var employeeDetails = (await _userManagementService.GetUserListAsync(userId: userId)).FirstOrDefault();
                if (employeeDetails == null) return LeaveValidationResult.Invalid("Employee not found.");
                if (applyWfhRequest.NumberOfDays <= 0)
                    return LeaveValidationResult.Invalid("Number of days must be greater than zero.");

                var canApply = await CanApplyWfh(userId, applyWfhRequest.FromDate, applyWfhRequest.ToDate, applyWfhRequest.NumberOfDays);

                if (!canApply.CanApply)
                    return canApply;

                // TODO: (Later)Get the real number of days excluding holidays and weekends if policy specifies
                decimal totalCalendarDays = (decimal)((applyWfhRequest.ToDate.ToDateTime(TimeOnly.MinValue) - applyWfhRequest.FromDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1);

                if (applyWfhRequest.IsMedical && string.IsNullOrWhiteSpace(applyWfhRequest.WfhReasonDocument))
                    return LeaveValidationResult.Invalid("Work from home supporting document is required for medical request.");
                string uploadedDocumentUrl = string.Empty;

                if (applyWfhRequest.IsMedical && !string.IsNullOrWhiteSpace(applyWfhRequest.WfhReasonDocument))
                {
                    uploadedDocumentUrl = await _wfhTransactionService.UploadWFHDocumentAsync(applyWfhRequest.WfhReasonDocument, userId);
                }

                // Effective Policy check for RequiresManagerApproval
                var wfhPolicies = await _wfhPolicyService.GetWfhPolicyAsync(employeeDetails.CompanyId, employeeDetails.GradeId);
                var wfhPolicy = wfhPolicies?.FirstOrDefault(wp => wp.IsActive
                    && wp.EffectiveFrom <= applyWfhRequest.FromDate
                    && (wp.EffectiveTo ?? DateOnly.MaxValue) >= applyWfhRequest.ToDate);

                if (wfhPolicy == null)
                {
                    return LeaveValidationResult.Invalid("No active work from home policy found or policy not effective for the requested dates.");
                }

                // Validate Employee Grade is active
                var employeeGrade = await _employeeGradeService.GetEmployeeGradeAsync(employeeDetails.GradeId);
                if (employeeGrade == null || !employeeGrade.IsActive)
                {
                    return LeaveValidationResult.Invalid("Employee Grade is inactive and cannot be used for work from home application.");
                }

                // Validate Employee Type is active
                if (employeeDetails.EmpTypeId.HasValue)
                {
                    var employeeType = await _employeeTypeService.GetEmployeeTypeAsync(employeeDetails.EmpTypeId.Value);
                    if (employeeType == null || !employeeType.IsActive)
                    {
                        return LeaveValidationResult.Invalid("Employee Type is inactive. Work from home application cannot be processed.");
                    }
                }

                if (!wfhPolicy.RequiresManagerApproval)
                {
                    defaultTransactionStatus = LeaveStatusConstants.Approved;
                }

                var wfhTransaction = new WfhTransactionDto
                {
                    EmpId = userId,
                    FromDate = applyWfhRequest.FromDate,
                    ToDate = applyWfhRequest.ToDate,
                    NumberOfDays = totalCalendarDays,
                    WfhReason = applyWfhRequest.WfhReason,
                    Status = defaultTransactionStatus,
                    IsMedical = applyWfhRequest.IsMedical,
                    WfhReasonDocument = uploadedDocumentUrl,
                    EmergencyContact = applyWfhRequest.EmergencyContact,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                if (isProxy)
                {
                    var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;

                    var proxyActor = string.IsNullOrWhiteSpace(actorUserName)
                        ? loggedInUserId.ToString()
                        : $"{actorUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyApply (override) by {proxyActor} at {DateTime.UtcNow:O}";
                    wfhTransaction.Remarks = string.IsNullOrWhiteSpace(wfhTransaction.Remarks)
                        ? proxyNote
                        : $"{wfhTransaction.Remarks}\n{proxyNote}";

                    wfhTransaction.ActionByUserName = actorUserName;
                }
                else
                {
                    var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;
                    wfhTransaction.ActionByUserName = actorUserName;
                }

                createdWfhTransactionDto = await _wfhTransactionService.CreateWFHTransactionAsync(wfhTransaction);

                // Only update/create balance if auto-approved
                if (defaultTransactionStatus == LeaveStatusConstants.Approved)
                {
                    var wfhBalances = await _wfhBalanceService.GetWfhBalanceAsync(empId: createdWfhTransactionDto.EmpId, year: currentYear);
                    var wfhBalance = wfhBalances.FirstOrDefault() ?? new();

                    if (wfhBalance.WfhBalanceId != 0)
                    {
                        wfhBalance.Balance -= createdWfhTransactionDto.NumberOfDays;
                        wfhBalance.WfhUsedInMonth += createdWfhTransactionDto.NumberOfDays;
                        wfhBalance.WfhUsedInYear += createdWfhTransactionDto.NumberOfDays;
                        wfhBalance.LastUpdatedAt = DateTime.UtcNow;
                        await _wfhBalanceService.UpdateWfhBalanceAsync(wfhBalance);
                    }
                    else
                    {
                        var caculatedBalance = 0.0m;

                        // If MaxWfhPerMonth is null Check MaxWfhPerYear and set balance accordingly
                        if (wfhPolicy.MaxWfhPerMonth is null && wfhPolicy.MaxWfhPerYear is not null)
                        {
                            caculatedBalance = (decimal)wfhPolicy.MaxWfhPerYear;
                        }

                        if (wfhPolicy.MaxWfhPerMonth is not null)
                        {
                            caculatedBalance = (decimal)wfhPolicy.MaxWfhPerMonth;
                        }

                        wfhBalance = new WfhBalanceDto
                        {
                            EmpId = createdWfhTransactionDto.EmpId,
                            Year = currentYear,
                            Balance = caculatedBalance,
                            WfhUsedInMonth = 0.0m,
                            WfhUsedInYear = 0.0m,
                            Month = (short)createdWfhTransactionDto.ToDate.Month,
                            LastUpdatedAt = DateTime.UtcNow,
                        };

                        var createdWfhBalance = await _wfhBalanceService.CreateWfhBalanceAsync(wfhBalance);

                        // Update Balance after creation
                        createdWfhBalance.Balance -= createdWfhTransactionDto.NumberOfDays;
                        createdWfhBalance.WfhUsedInMonth += createdWfhTransactionDto.NumberOfDays;
                        createdWfhBalance.WfhUsedInYear += createdWfhTransactionDto.NumberOfDays;
                        createdWfhBalance.LastUpdatedAt = DateTime.UtcNow;
                        await _wfhBalanceService.UpdateWfhBalanceAsync(createdWfhBalance);
                    }
                }

                // Notify Reporting Manager if required
                if (!wfhPolicy.RequiresManagerApproval && createdWfhTransactionDto.Status == LeaveStatusConstants.Approved)
                {
                    // Notify the employee on auto-approval of the work from home application.
                    await _wfhNotificationService.NotifyWfhApplicationResponse(createdWfhTransactionDto);
                    await _wfhEmailService.SendResponse(createdWfhTransactionDto);
                    AppLogger.Info($"Notification sent to employee {createdWfhTransactionDto.EmpId} for auto-approved work from home request {createdWfhTransactionDto.WfhTransactionId}");
                }
                else
                {
                    var managerDetails = (await _userManagementService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();

                    // Notify the employee's reporting manager on the work from home application.
                    await _wfhNotificationService.NotifyWfhApplicationReview(createdWfhTransactionDto);
                    await _wfhEmailService.SendForApproval(createdWfhTransactionDto);
                    AppLogger.Info($"Notification sent to manager {managerDetails.UserId} for work from home request {createdWfhTransactionDto.WfhTransactionId}");
                }

                AppLogger.Info($"ApplyWfh completed for EmpId: {userId}");

                return new LeaveValidationResult
                {
                    CanApply = true,
                    Success = true,
                    Data = createdWfhTransactionDto
                };
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ApplyWfh: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> ApproveWfh(long wfhTransactionId, int approvedBy, string? remarks = null)
        {
            AppLogger.Info($"ApproveWfh started for WfhTransactionId: {wfhTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();
                var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
                var currentYear = (short)DateTime.UtcNow.Year;
                var wfhTransaction = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
                if (wfhTransaction == null)
                {
                    throw new ArgumentException("Cannot approve work from home request. Work from home transaction not found.");
                }

                // Set remarks if provided
                if (!string.IsNullOrWhiteSpace(remarks))
                {
                    wfhTransaction.Remarks = remarks;
                }

                // Check Permission
                var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApprover);
                var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApproverOverride);
                if (!canApprove && !canOverride)
                    throw new ArgumentException("Cannot approve work from home request. User does not have permission.");

                if (canOverride)
                {
                    var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;

                    var proxyActor = string.IsNullOrWhiteSpace(actorUserName)
                        ? loggedInUserId.ToString()
                        : $"{actorUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyApprove by {proxyActor} at {DateTime.UtcNow:O}";
                    wfhTransaction.Remarks = string.IsNullOrWhiteSpace(wfhTransaction.Remarks)
                        ? proxyNote
                        : $"{wfhTransaction.Remarks}\n{proxyNote}";

                    wfhTransaction.ActionByUserName = actorUserName;
                }
                else
                {
                    var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                        .FirstOrDefault()?.UserName;
                    wfhTransaction.ActionByUserName = actorUserName;
                }

                // Check Employee Details
                var employeeDetails = (await _userManagementService.GetUserListAsync(userId: wfhTransaction.EmpId)).FirstOrDefault();
                if (employeeDetails == null) throw new ArgumentException("Employee not found.");

                // Check is Reporting Manager
                if (!canOverride)
                {
                    var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(loggedInUserId, new());
                    if (!reportingTeamUserIds.Contains(wfhTransaction.EmpId))
                        throw new ArgumentException("Cannot approve work from home request. User is not a reporting manager.");
                }

                // Validate the work from home application exists and is pending approval.
                if (wfhTransaction.Status != LeaveStatusConstants.Pending)
                    throw new ArgumentException("Cannot approve work from home request. Work from home request already approved.");

                // Validate Work from Home application Backward and Forward dates
                // Backward work from home requests are allowed only up to 60 days from the current date.
                // Forward work from home requests are allowed only up to 180 days from the current date.
                var backwardLimitDate = currentDate.AddDays(BackwardWfhDaysLimit);
                var forwardLimitDate = currentDate.AddDays(ForwardWfhDaysLimit);
                if (wfhTransaction.FromDate < backwardLimitDate)
                {
                    throw new ArgumentException("Work from home request cannot be approved for dates earlier than 60 days from today.");
                }
                if (wfhTransaction.FromDate > forwardLimitDate)
                {
                    throw new ArgumentException("Work from home request cannot be approved for dates beyond 180 days from today.");
                }

                // Check for overlapping approved Leave requests and revoke them using ConflictResolutionService
                AppLogger.Info($"Checking for overlapping Leave requests for EmpId: {wfhTransaction.EmpId}, WFH period: {wfhTransaction.FromDate} to {wfhTransaction.ToDate}");

                var revokedLeaveCount = await _conflictResolutionService.RevokeConflictingLeavesAsync(
                    wfhTransactionId,
                    wfhTransaction.EmpId,
                    wfhTransaction.FromDate,
                    wfhTransaction.ToDate,
                    loggedInUserId
                );

                if (revokedLeaveCount > 0)
                {
                    AppLogger.Info($"Successfully revoked {revokedLeaveCount} conflicting leave request(s)");
                }

                // Get Policy Info
                var wfhPolicies = await _wfhPolicyService.GetWfhPolicyAsync(employeeDetails.CompanyId, employeeDetails.GradeId);
                var wfhPolicy = wfhPolicies?.FirstOrDefault();

                // Validate Employee Grade is active
                var employeeGrade = await _employeeGradeService.GetEmployeeGradeAsync(employeeDetails.GradeId);
                if (employeeGrade == null || !employeeGrade.IsActive)
                {
                    throw new ArgumentException("Employee Grade is inactive and cannot be assigned to a policy. Work from home request cannot be approved.");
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

                // Deduct balance on approval
                var wfhBalances = await _wfhBalanceService.GetWfhBalanceAsync(empId: wfhTransaction.EmpId, year: currentYear);
                var wfhBalance = wfhBalances.FirstOrDefault() ?? new();

                if (wfhBalance.WfhBalanceId != 0)
                {
                    wfhBalance.Balance -= wfhTransaction.NumberOfDays;
                    wfhBalance.WfhUsedInMonth += wfhTransaction.NumberOfDays;
                    wfhBalance.WfhUsedInYear += wfhTransaction.NumberOfDays;
                    wfhBalance.LastUpdatedAt = DateTime.UtcNow;
                    await _wfhBalanceService.UpdateWfhBalanceAsync(wfhBalance);
                }
                else
                {
                    var caculatedBalance = 0.0m;

                    // If MaxWfhPerMonth is null Check MaxWfhPerYear and set balance accordingly
                    if (wfhPolicy.MaxWfhPerMonth is null && wfhPolicy.MaxWfhPerYear is not null)
                    {
                        caculatedBalance = (decimal)wfhPolicy.MaxWfhPerYear;
                    }

                    if (wfhPolicy.MaxWfhPerMonth is not null)
                    {
                        caculatedBalance = (decimal)wfhPolicy.MaxWfhPerMonth;
                    }

                    wfhBalance = new WfhBalanceDto
                    {
                        EmpId = wfhTransaction.EmpId,
                        Year = currentYear,
                        Balance = caculatedBalance,
                        WfhUsedInMonth = 0.0m,
                        WfhUsedInYear = 0.0m,
                        Month = (short)wfhTransaction.ToDate.Month,
                        LastUpdatedAt = DateTime.UtcNow,
                    };

                    var createdWfhBalance = await _wfhBalanceService.CreateWfhBalanceAsync(wfhBalance);

                    // Update Balance after creation
                    createdWfhBalance.Balance -= wfhTransaction.NumberOfDays;
                    createdWfhBalance.WfhUsedInMonth += wfhTransaction.NumberOfDays;
                    createdWfhBalance.WfhUsedInYear += wfhTransaction.NumberOfDays;
                    createdWfhBalance.LastUpdatedAt = DateTime.UtcNow;

                    await _wfhBalanceService.UpdateWfhBalanceAsync(createdWfhBalance);
                }

                wfhTransaction.Status = LeaveStatusConstants.Approved;
                wfhTransaction.StatusChangedBy = approvedBy;
                wfhTransaction.EditedBy = approvedBy;
                wfhTransaction.UpdatedAt = DateTime.UtcNow;
                wfhTransaction.IsRead = true;

                var updatedWfhTransaction = await _wfhTransactionService.UpdateWFHTransactionAsync(wfhTransaction);
                //Recalculates the attendance for the approved WFH period
                await RecalculateAttendanceIfRequiredAsync(
                    wfhTransaction.WfhTransactionId,
                    wfhTransaction.EmpId,
                    wfhTransaction.FromDate,
                    wfhTransaction.ToDate);

                await _wfhNotificationService.NotifyWfhApplicationResponse(updatedWfhTransaction);
                await _wfhEmailService.SendResponse(updatedWfhTransaction);

                AppLogger.Info($"ApproveWfh completed for WfhTransactionId: {wfhTransactionId}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ApproveWfh: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<LeaveValidationResult> CanApplyWfh(int empId, DateOnly startDate, DateOnly endDate, decimal numberOfDays)
        {
            AppLogger.Info($"CanApplyWfh started for EmpId: {empId}");
            try
            {
                var currentDate = DateTime.UtcNow.Date;

                if (startDate > endDate)
                    return LeaveValidationResult.Invalid("Invalid date range.");

                var users = await _userManagementService.GetUserListAsync(userId: empId);
                var employee = users?.FirstOrDefault();
                if (employee == null || !(employee.IsActive ?? false))
                    return LeaveValidationResult.Invalid("Employee is invalid or inactive.");

                // Validate work from home policy
                var wfhPolicies = await _wfhPolicyService.GetWfhPolicyAsync(employee.CompanyId, employee.GradeId);
                var wfhPolicy = wfhPolicies?.FirstOrDefault();
                if (wfhPolicy == null || !wfhPolicy.IsActive)
                {
                    return LeaveValidationResult.Invalid("No active work from home policy found");
                }

                // Validate Employee Grade is active
                var employeeGrade = await _employeeGradeService.GetEmployeeGradeAsync(employee.GradeId);
                if (employeeGrade == null || !employeeGrade.IsActive)
                {
                    return LeaveValidationResult.Invalid("Employee Grade is inactive and cannot be used for work from home application.");
                }

                // Validate Employee Type is active
                if (employee.EmpTypeId.HasValue)
                {
                    var employeeType = await _employeeTypeService.GetEmployeeTypeAsync(employee.EmpTypeId.Value);
                    if (employeeType == null || !employeeType.IsActive)
                    {
                        return LeaveValidationResult.Invalid("Employee Type is inactive. Please select an active Employee Type.");
                    }
                }

                // Validate wfhpolicy max days per year
                var currentYear = DateTime.UtcNow.Year;
                var wfhTransactions = await _wfhTransactionService.GetWFHTransactionsByEmployeeIdAsync(empId);
                var approvedWfhThisYear = wfhTransactions
                    .Where(wfh => wfh.Status == LeaveStatusConstants.Approved &&
                                  wfh.FromDate.Year == currentYear)
                    .ToList();
                decimal totalApprovedDaysThisYear = approvedWfhThisYear.Sum(wfh => wfh.NumberOfDays);
                decimal projectedTotalDays = totalApprovedDaysThisYear + numberOfDays;
                if (projectedTotalDays > wfhPolicy.MaxWfhPerYear)
                {
                    return LeaveValidationResult.Invalid($"Applying for these work from home days would exceed the maximum allowed days per year ({wfhPolicy.MaxWfhPerYear} days).");
                }

                // Validate wfhpolicy max days per month
                var approvedWfhThisMonth = wfhTransactions
                    .Where(wfh => wfh.Status == LeaveStatusConstants.Approved &&
                                  wfh.FromDate.Year == currentYear &&
                                  wfh.FromDate.Month == startDate.Month)
                    .ToList();
                decimal totalApprovedDaysThisMonth = approvedWfhThisMonth.Sum(wfh => wfh.NumberOfDays);
                decimal projectedTotalDaysMonth = totalApprovedDaysThisMonth + numberOfDays;
                if (projectedTotalDaysMonth > wfhPolicy.MaxWfhPerMonth)
                {
                    return LeaveValidationResult.Invalid($"Applying for these work from home days would exceed the maximum allowed days per month ({wfhPolicy.MaxWfhPerMonth} days).");
                }


                if (!string.IsNullOrWhiteSpace(employee.EmpTypeName) &&
                    !employee.EmpTypeName.Equals("Full Time", StringComparison.OrdinalIgnoreCase))
                {
                    return LeaveValidationResult.Invalid("Work from home is only applicable for Full-Time employees.");
                }

                var existingTxns = await _wfhTransactionService.GetWFHTransactionsByEmployeeIdAsync(empId);

                // Overlap check with existing WFH transactions (Pending or Approved)
                bool hasOverlap = existingTxns.Any(wfh =>
                {
                    return (startDate <= wfh.FromDate) && (endDate >= wfh.ToDate) &&
                          (wfh.Status == LeaveStatusConstants.Approved || wfh.Status == LeaveStatusConstants.Pending);
                });

                if (hasOverlap)
                    return LeaveValidationResult.Invalid("The dates overlap with existing work from home requests.");

                // Calculate expected days (inclusive)
                decimal expectedDays = (decimal)((endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1);

                if (numberOfDays != expectedDays)
                    return LeaveValidationResult.Invalid("Number of days is incorrect.");

                AppLogger.Info($"CanApplyWfh completed for EmpId: {empId}");
                return LeaveValidationResult.Valid();
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in CanApplyWfh: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<PagedResult<WfhTransactionDto>> GetWfhHistory(WfhHistoryQuery query)
        {
            AppLogger.Info($"GetWfhHistory started for EmpId: {query?.EmpId}");
            try
            {
                ArgumentNullException.ThrowIfNull(query, nameof(query));

                // Get Current Logged in User ID
                int loggedInUserId = _user.UserIdInt();
                Guid loggedInUserCompanyId = _user.CompanyId();

                bool canViewSelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhViewSelf);
                bool canViewTeam = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhViewTeam);
                bool canViewCompany = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhViewCompany);

                var dbQuery = new WfhHistoryQuery();
                // Always prioritize self access if query requests only own records
                if (query.EmpId.HasValue && query.EmpId.Value == loggedInUserId && canViewSelf)
                {
                    dbQuery.EmpId = loggedInUserId;
                }
                // If ViewLeaveTeam is true, fetch work from home records for all team members under the current user's supervision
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
                    // No permissions to view work from home records
                    return new PagedResult<WfhTransactionDto>();
                }

                // Add other filters from the query
                dbQuery.Status = query.Status;
                dbQuery.PageNumber = query.PageNumber;
                dbQuery.PageSize = query.PageSize;
                dbQuery.SortBy = query.SortBy;
                dbQuery.SortOrder = query.SortOrder;
                dbQuery.SearchTerm = query.SearchTerm;
                dbQuery.FromDate = query.FromDate;
                dbQuery.ToDate = query.ToDate;

                var wfhHistory = await _wfhTransactionService.GetWFHTransactionsAsync(dbQuery);

                AppLogger.Info($"GetWfhHistory completed for EmpId: {query?.EmpId}");
                return wfhHistory ?? new PagedResult<WfhTransactionDto>();
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetWfhHistory: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id)
        {
            AppLogger.Info($"GetWfhTransactionByIdAsync started for Id: {id}");
            try
            {
                var txn = await _wfhTransactionService.GetWFHTransactionByIdAsync(id);
                if (txn.WfhTransactionId <= 0)
                    throw new KeyNotFoundException("WFH transaction not found.");

                AppLogger.Info($"GetWfhTransactionByIdAsync completed for Id: {id}");
                return txn;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in GetWfhTransactionByIdAsync: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> RejectWfh(long wfhTransactionId, int rejectedBy, string? remarks = null)
        {
            AppLogger.Info($"RejectWfh started for WfhTransactionId: {wfhTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();

                var wfhTransaction = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
                if (wfhTransaction == null) return false;

                // Set remarks if provided
                if (!string.IsNullOrWhiteSpace(remarks))
                {
                    wfhTransaction.Remarks = remarks;
                }

                if (wfhTransaction.Status != LeaveStatusConstants.Pending)
                    return false;

                var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApprover);
                var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApproverOverride);
                if (!canApprove && !canOverride)
                    return false;

                if (!canOverride)
                {
                    var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(loggedInUserId, new());
                    if (!reportingTeamUserIds.Contains(wfhTransaction.EmpId))
                        return false;
                }

                var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                    .FirstOrDefault()?.UserName;

                if (canOverride)
                {
                    var proxyActor = string.IsNullOrWhiteSpace(actorUserName)
                        ? loggedInUserId.ToString()
                        : $"{actorUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyReject by {proxyActor} at {DateTime.UtcNow:O}";
                    wfhTransaction.Remarks = string.IsNullOrWhiteSpace(wfhTransaction.Remarks)
                        ? proxyNote
                        : $"{wfhTransaction.Remarks}\n{proxyNote}";
                }

                wfhTransaction.ActionByUserName = actorUserName;

                wfhTransaction.Status = LeaveStatusConstants.Rejected;
                wfhTransaction.StatusChangedBy = rejectedBy;
                wfhTransaction.EditedBy = rejectedBy;
                wfhTransaction.UpdatedAt = DateTime.UtcNow;
                wfhTransaction.IsRead = true;

                var updatedWfhTransaction = await _wfhTransactionService.UpdateWFHTransactionAsync(wfhTransaction);
                await _wfhNotificationService.NotifyWfhApplicationResponse(updatedWfhTransaction);
                await _wfhEmailService.SendResponse(updatedWfhTransaction);

                AppLogger.Info($"RejectWfh completed for WfhTransactionId: {wfhTransactionId}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in RejectWfh: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> RevokeWfh(long wfhTransactionId, int cancelledBy, string? remarks = null)
        {
            AppLogger.Info($"RevokeWfh started for WfhTransactionId: {wfhTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();
                var currentYear = (short)DateTime.UtcNow.Year;

                var txn = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
                if (txn == null) return false;

                // Append revoke remarks if provided
                if (!string.IsNullOrWhiteSpace(remarks))
                {
                    if (string.IsNullOrWhiteSpace(txn.Remarks))
                    {
                        txn.Remarks = $"Revoke Remarks Below:\n{remarks}";
                    }
                    else
                    {
                        txn.Remarks = $"{txn.Remarks}\nRevoke Remarks Below:\n{remarks}";
                    }
                }

                if (txn.Status != LeaveStatusConstants.Approved)
                    return false;

                var canSelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionSelf, new());
                var canApprove = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApprover, new());
                var canOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionApproverOverride, new());

                if (!canSelf && !canApprove && !canOverride)
                    return false;

                if (!canOverride && canApprove)
                {
                    var reportingTeamUserIds = await _user.GetReportingTeamUserIdsAsync(loggedInUserId, new());
                    if (!reportingTeamUserIds.Contains(txn.EmpId))
                        return false;
                }

                var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                    .FirstOrDefault()?.UserName;

                if (canOverride)
                {
                    var proxyActor = string.IsNullOrWhiteSpace(actorUserName)
                        ? loggedInUserId.ToString()
                        : $"{actorUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyRevoke by {proxyActor} at {DateTime.UtcNow:O}";
                    txn.Remarks = string.IsNullOrWhiteSpace(txn.Remarks)
                        ? proxyNote
                        : $"{txn.Remarks}\n{proxyNote}";
                }

                txn.ActionByUserName = actorUserName;

                txn.Status = LeaveStatusConstants.Revoked;
                txn.StatusChangedBy = cancelledBy;
                txn.EditedBy = cancelledBy;
                txn.UpdatedAt = DateTime.UtcNow;
                txn.IsRead = true;

                await _wfhTransactionService.UpdateWFHTransactionAsync(txn);

                // Restore WFH balance
                var wfhBalances = await _wfhBalanceService.GetWfhBalanceAsync(empId: txn.EmpId, year: currentYear);
                var wfhBalance = wfhBalances.FirstOrDefault();

                if (wfhBalance != null)
                {
                    wfhBalance.Balance += txn.NumberOfDays;
                    wfhBalance.WfhUsedInMonth -= txn.NumberOfDays;
                    wfhBalance.WfhUsedInYear -= txn.NumberOfDays;
                    await _wfhBalanceService.UpdateWfhBalanceAsync(wfhBalance);
                }

                AppLogger.Info($"RevokeWfh completed for WfhTransactionId: {wfhTransactionId}");

                //Recalculates the attendance for the revoked WFH period
                await RecalculateAttendanceIfRequiredAsync(
                txn.WfhTransactionId,
                txn.EmpId,
                txn.FromDate,
                txn.ToDate);

                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in RevokeWfh: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<bool> WithdrawWfh(long wfhTransactionId, int withdrawnBy)
        {
            AppLogger.Info($"WithdrawWfh started for WfhTransactionId: {wfhTransactionId}");
            try
            {
                var loggedInUserId = _user.UserIdInt();
                var txn = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
                if (txn == null) return false;

                if (txn.Status != LeaveStatusConstants.Pending)
                    // Only pending WFH requests can be withdrawn
                    return false;

                var canSelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionSelf, new());
                var canSelfOverride = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.WFHManagement.WfhActionSelfOverride, new());

                var isProxy = txn.EmpId != loggedInUserId;
                if ((isProxy && !canSelfOverride) || (!isProxy && !canSelf && !canSelfOverride))
                    return false;

                var actorUserName = (await _userManagementService.GetUserListAsync(userId: loggedInUserId))
                    .FirstOrDefault()?.UserName;

                if (isProxy && canSelfOverride)
                {
                    var proxyActor = string.IsNullOrWhiteSpace(actorUserName)
                        ? loggedInUserId.ToString()
                        : $"{actorUserName} ({loggedInUserId})";

                    var proxyNote = $"ProxyWithdraw  by {proxyActor} at {DateTime.UtcNow:O}";
                    txn.Remarks = string.IsNullOrWhiteSpace(txn.Remarks)
                        ? proxyNote
                        : $"{txn.Remarks}\n{proxyNote}";
                }

                txn.ActionByUserName = actorUserName;

                txn.Status = LeaveStatusConstants.Withdrawn;
                txn.StatusChangedBy = withdrawnBy;
                txn.EditedBy = withdrawnBy;
                txn.UpdatedAt = DateTime.UtcNow;
                txn.IsRead = true;

                await _wfhTransactionService.UpdateWFHTransactionAsync(txn);

                AppLogger.Info($"WithdrawWfh completed for WfhTransactionId: {wfhTransactionId}");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in WithdrawWfh: {ex.Message}", ex);
                throw;
            }
        }

        public async Task<BulkWFHActionResponse> BulkWFHAction(List<long> wfhTransactionIds, int status, int actionedBy)
        {
            AppLogger.Info($"BulkWFHAction started for status: {status}, actionedBy: {actionedBy}");
            var response = new BulkWFHActionResponse();
            foreach (var wfhTransactionId in wfhTransactionIds)
            {
                try
                {
                    bool result;
                    if (status == LeaveStatusConstants.Approved)
                    {
                        result = await ApproveWfh(wfhTransactionId, actionedBy);
                    }
                    else if (status == LeaveStatusConstants.Rejected)
                    {
                        result = await RejectWfh(wfhTransactionId, actionedBy);
                    }
                    else
                    {
                        result = false;
                    }

                    if (result)
                    {
                        response.ProcessedIds.Add(wfhTransactionId);
                    }
                    else
                    {
                        response.FailedIds.Add(wfhTransactionId);
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"Error processing work from home transaction {wfhTransactionId}: {ex.Message}", ex);
                    response.FailedIds.Add(wfhTransactionId);
                }
            }
            AppLogger.Info($"BulkWFHAction completed for status: {status}, actionedBy: {actionedBy}");
            return response;
        }

        private async Task RecalculateAttendanceIfRequiredAsync(
        long wfhTransactionId,
        int empId,
        DateOnly fromDate,
        DateOnly toDate)
        {
            try
            {
                AppLogger.Info(
                    $"[WFH][RecalcTrigger] Txn={wfhTransactionId} User={empId} " +
                    $"Range={fromDate} → {toDate}");

                await _attendancePunchService.RecalculateAttendanceAsync(
                    empId,
                    fromDate,
                    toDate,
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                // ❗ DO NOT BLOCK WFH ACTION
                AppLogger.Error(
                    $"[WFH][RecalcFailed] Txn={wfhTransactionId} User={empId}", ex);
            }
        }

    }
}
