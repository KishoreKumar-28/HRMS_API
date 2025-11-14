using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Application.Interfaces.HolidayService;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Entity;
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
        private readonly PermissionSettings _permissions;
        private readonly IWfhEmailService _wfhEmailService;
        private readonly INotificationService _notificationService;
        private readonly IWfhNotificationService _wfhNotificationService;
        private readonly IWfhPolicyService _wfhPolicyService;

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
            IWfhPolicyService wfhPolicyService)
        {
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
            _wfhTransactionService = wfhTransactionService ?? throw new ArgumentNullException(nameof(wfhTransactionService));
            _assignShiftService = assignShiftService ?? throw new ArgumentNullException(nameof(assignShiftService));
            _holidayService = holidayService ?? throw new ArgumentNullException(nameof(holidayService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(permissions));
            _wfhEmailService = wfhEmailService ?? throw new ArgumentNullException(nameof(wfhEmailService));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
            _wfhNotificationService = wfhNotificationService ?? throw new ArgumentNullException(nameof(wfhNotificationService));
            _wfhPolicyService = wfhPolicyService ?? throw new ArgumentNullException(nameof(wfhPolicyService));
        }

        public async Task<LeaveValidationResult> ApplyWfh(ApplyWfhRequest applyWfhRequest, int createdBy)
        {
            ArgumentNullException.ThrowIfNull(applyWfhRequest, nameof(applyWfhRequest));

            // Basic sanity for days
            if (applyWfhRequest.NumberOfDays <= 0)
                return LeaveValidationResult.Invalid("Number of days must be greater than zero.");

            // Validate basic rules via CanApplyWfh
            var canApply = await CanApplyWfh(applyWfhRequest.EmpId, applyWfhRequest.FromDate, applyWfhRequest.ToDate, applyWfhRequest.NumberOfDays);
            if (!canApply.CanApply)
                return canApply;
            
            // Validate medical document requirement
            if (applyWfhRequest.IsMedical && string.IsNullOrWhiteSpace(applyWfhRequest.WfhReasonDocument))
                return LeaveValidationResult.Invalid("Work from home supporting document is required for medical request.");

            string uploadedDocumentUrl = string.Empty;
            if (applyWfhRequest.IsMedical && !string.IsNullOrWhiteSpace(applyWfhRequest.WfhReasonDocument))
            {
                uploadedDocumentUrl = await _wfhTransactionService.UploadWFHDocumentAsync(applyWfhRequest.WfhReasonDocument, applyWfhRequest.EmpId);
            }

            var wfhTransaction = new WfhTransactionDto
            {
                EmpId = applyWfhRequest.EmpId,
                FromDate = applyWfhRequest.FromDate,
                ToDate = applyWfhRequest.ToDate,
                NumberOfDays = applyWfhRequest.NumberOfDays,
                WfhReason = applyWfhRequest.WfhReason,
                Remarks = applyWfhRequest.Remarks,
                Status = LeaveStatusConstants.Pending,
                IsMedical = applyWfhRequest.IsMedical,
                WfhReasonDocument = uploadedDocumentUrl,
                EmergencyContact = applyWfhRequest.EmergencyContact,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _wfhTransactionService.CreateWFHTransactionAsync(wfhTransaction);

            // Notify Reporting Manager
            // Get employee details
            var employeeDetails = (await _userManagementService.GetUserListAsync(userId: wfhTransaction.EmpId)).FirstOrDefault();
            if (employeeDetails == null) return LeaveValidationResult.Invalid("Employee not found.");

            // Get manager details
            var managerDetails = (await _userManagementService.GetUserListAsync(userId: employeeDetails.ReportingTo ?? 0)).FirstOrDefault();
            if (managerDetails == null) return LeaveValidationResult.Invalid("Manager not found.");

            // Notify the employee's reporting manager on the work from home application.
            await _notificationService.SendNotificationAsync(
                            managerDetails.UserId,
                            "Work from Home Request Pending Review",
                            $"A work from home request has been submitted by {employeeDetails.UserName} for {wfhTransaction.FromDate} {wfhTransaction.ToDate}.",
                            NotificationActions.APPROVE_WFH,
                            wfhTransaction.WfhTransactionId.ToString(),
                            new CancellationToken());

            AppLogger.Info($"Notification sent to manager {managerDetails.UserId} for work from home request {wfhTransaction.WfhTransactionId}");

            await _wfhNotificationService.NotifyWfhApplicationReview(wfhTransaction);
            await _wfhEmailService.SendForApproval(wfhTransaction);

            return LeaveValidationResult.Valid();
        }

        public async Task<bool> ApproveWfh(long wfhTransactionId, int approvedBy)
        {
            var wfhTransaction = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
            if (wfhTransaction == null) return false;

            if (wfhTransaction.Status == LeaveStatusConstants.Pending)
            {
                wfhTransaction.Status = LeaveStatusConstants.Approved;
                wfhTransaction.StatusChangedBy = approvedBy;
                wfhTransaction.EditedBy = approvedBy;
                wfhTransaction.UpdatedAt = DateTime.UtcNow;

                await _wfhTransactionService.UpdateWFHTransactionAsync(wfhTransaction);
                
                await _wfhNotificationService.NotifyWfhApplicationResponse(wfhTransaction);
                await _wfhEmailService.SendResponse(wfhTransaction);

                return true;
            }

            return false;
        }

        public async Task<LeaveValidationResult> CanApplyWfh(int empId, DateOnly startDate, DateOnly endDate, decimal numberOfDays)
        {
            if (startDate > endDate)
                return LeaveValidationResult.Invalid("Invalid date range.");

            var users = await _userManagementService.GetUserListAsync(userId: empId);
            var employee = users?.FirstOrDefault();
            if (employee == null || !(employee.IsActive ?? false))
                return LeaveValidationResult.Invalid("Employee is invalid or inactive.");

            // Validate work from home policy
            var wfhPolicies = await _wfhPolicyService.GetWfhPolicyAsync(employee.CompanyId, 0);
            var wfhPolicy = wfhPolicies?.FirstOrDefault();
            if (wfhPolicy == null || !wfhPolicy.IsActive)
            {
                return LeaveValidationResult.Invalid("No active work from home policy found");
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

            // Calculate expected days (inclusive)
            decimal expectedDays = (decimal)((endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1);

            if (numberOfDays != expectedDays)
                return LeaveValidationResult.Invalid("Number of days is incorrect.");

            var existingTxns = await _wfhTransactionService.GetWFHTransactionsByEmployeeIdAsync(empId);

            // Overlap check with existing WFH transactions (Pending or Approved)
            bool hasOverlap = existingTxns.Any(wfh =>
            {
                return (startDate <= wfh.FromDate) && (endDate >= wfh.ToDate) &&
                      (wfh.Status == LeaveStatusConstants.Approved || wfh.Status == LeaveStatusConstants.Pending);
            });

            if (hasOverlap)
                return LeaveValidationResult.Invalid("The dates overlap with existing work from home requests.");

            return LeaveValidationResult.Valid();
        }

        public async Task<PagedResult<WfhTransactionDto>> GetWfhHistory(WfhHistoryQuery query)
        {
            ArgumentNullException.ThrowIfNull(query, nameof(query));

            // Get Current Logged in User ID
            int loggedInUserId = _user.UserIdInt();
            Guid loggedInUserCompanyId = _user.CompanyId();

            bool canViewSelf = await _user.HasPermissionAsync(loggedInUserId, _permissions.WFHManagement.WfhViewSelf);
            bool canViewTeam = await _user.HasPermissionAsync(loggedInUserId, _permissions.WFHManagement.WfhViewTeam);
            bool canViewCompany = await _user.HasPermissionAsync(loggedInUserId, _permissions.WFHManagement.WfhViewCompany);

            // If WfhViewSelf is true, set EmpId to the current user's ID
            if (canViewSelf && !canViewTeam)
            {
                query.EmpId = loggedInUserId;
                query.ReportingManagerId = null;
            }

            // If WfhViewTeam is true, fetch work from home records for all team members under the current user's supervision
            else if (canViewTeam)
            {
                // Get all team member user IDs reporting to current user
                var teamUserIds = await _user.GetReportingTeamUserIdsAsync(loggedInUserId, CancellationToken.None);
                // If no team members, fallback to self
                if (teamUserIds == null || teamUserIds.Count == 0)
                {
                    query.EmpId = loggedInUserId;
                    query.ReportingManagerId = null;
                }
                else
                {
                    // If EmpId is not set, show all team members
                    query.EmpId = null;
                    query.ReportingManagerId = loggedInUserId;
                }
            }

            else if (canViewCompany)
            {
                // Company-wide access, no need to filter by EmpId or ReportingManagerId
                query.EmpId = null;
                query.ReportingManagerId = null;
                query.CompanyId = loggedInUserCompanyId;
            }
            else
            {
                // No permissions to view work from home records
                return new PagedResult<WfhTransactionDto>();
            }

            var wfhHistory = await _wfhTransactionService.GetWFHTransactionsAsync(query);

            return wfhHistory ?? new PagedResult<WfhTransactionDto>();
        }

        public async Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id)
        {
            return await _wfhTransactionService.GetWFHTransactionByIdAsync(id);
        }

        public async Task<bool> RejectWfh(long wfhTransactionId, int rejectedBy)
        {
            var wfhTransaction = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
            if (wfhTransaction == null) return false;

            if (wfhTransaction.Status != LeaveStatusConstants.Pending)
                return false;

            wfhTransaction.Status = LeaveStatusConstants.Rejected;
            wfhTransaction.StatusChangedBy = rejectedBy;
            wfhTransaction.EditedBy = rejectedBy;
            wfhTransaction.UpdatedAt = DateTime.UtcNow;

            await _wfhTransactionService.UpdateWFHTransactionAsync(wfhTransaction);
            await _wfhNotificationService.NotifyWfhApplicationResponse(wfhTransaction);
            await _wfhEmailService.SendResponse(wfhTransaction);

            return true;
        }

        public async Task<bool> RevokeWfh(long wfhTransactionId, int cancelledBy)
        {
            var txn = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
            if (txn == null) return false;

            if (txn.Status != LeaveStatusConstants.Approved)
                return false;

            txn.Status = LeaveStatusConstants.Revoked;
            txn.StatusChangedBy = cancelledBy;
            txn.EditedBy = cancelledBy;
            txn.UpdatedAt = DateTime.UtcNow;

            await _wfhTransactionService.UpdateWFHTransactionAsync(txn);

            return true;
        }

        public async Task<bool> WithdrawWfh(long wfhTransactionId, int withdrawnBy)
        {
            var txn = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
            if (txn == null) return false;

            if (txn.Status != LeaveStatusConstants.Pending)
                return false;

            txn.Status = LeaveStatusConstants.Withdrawn;
            txn.StatusChangedBy = withdrawnBy;
            txn.EditedBy = withdrawnBy;
            txn.UpdatedAt = DateTime.UtcNow;

            await _wfhTransactionService.UpdateWFHTransactionAsync(txn);

            return true;
        }

        public async Task<BulkWFHActionResponse> BulkWFHAction(List<long> wfhTransactionIds, int status, int actionedBy)
        {
            if (status != LeaveStatusConstants.Approved && status != LeaveStatusConstants.Rejected)
            {
                throw new ArgumentException("Invalid status for bulk work from home action. Approve or Reject bulk action is only allowed.");
            }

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

            response.Success = response.ProcessedIds.Count >= 1;
            response.Message = $"The {response.ProcessedIds.Count} work from home transactions processed successfully." +
                              $"{response.ProcessedIds.Count} processed, {response.FailedIds.Count} failed out of {wfhTransactionIds.Count}.";

            return response;
        }
    }
}
