using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Application.Interfaces.HolidayService;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.JWT;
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

        public WfhManagerService(
            IUserManagementService userManagementService,
            IWfhTransactionService wfhTransactionService,
            IAssignShiftService assignShiftService,
            IHolidayService holidayService,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissions)
        {
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
            _wfhTransactionService = wfhTransactionService ?? throw new ArgumentNullException(nameof(wfhTransactionService));
            _assignShiftService = assignShiftService ?? throw new ArgumentNullException(nameof(assignShiftService));
            _holidayService = holidayService ?? throw new ArgumentNullException(nameof(holidayService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(permissions));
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
            if (applyWfhRequest.IsMedical && string.IsNullOrWhiteSpace(applyWfhRequest.WfhreasonDocument))
                return LeaveValidationResult.Invalid("Work from home supporting document is required for medical request.");

            string uploadedDocumentUrl = string.Empty;
            if (applyWfhRequest.IsMedical && !string.IsNullOrWhiteSpace(applyWfhRequest.WfhreasonDocument))
            {
                // Upload and get URL (service may validate size/type)
                // Ensure emp id is passed as long if service expects long
                uploadedDocumentUrl = await _wfhTransactionService.UploadWFHDocumentAsync(applyWfhRequest.WfhreasonDocument, applyWfhRequest.EmpId);
            }

            var wfhTransaction = new WfhTransactionDto
            {
                EmpId = applyWfhRequest.EmpId,
                FromDate = applyWfhRequest.FromDate,
                ToDate = applyWfhRequest.ToDate,
                NumberOfDays = applyWfhRequest.NumberOfDays,
                Wfhreason = applyWfhRequest.Wfhreason,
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

            return LeaveValidationResult.Valid();
        }

        public async Task<bool> ApproveWfh(long wfhTransactionId, int approvedBy)
        {
            var txn = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
            if (txn == null) return false;

            if (txn.Status == LeaveStatusConstants.Pending)
            {
                txn.Status = LeaveStatusConstants.Approved;
                txn.StatusChangedBy = approvedBy;
                txn.EditedBy = approvedBy;
                txn.UpdatedAt = DateTime.UtcNow;

                await _wfhTransactionService.UpdateWFHTransactionAsync(txn);
                return true;
            }

            return false;
        }

        public async Task<LeaveValidationResult> CanApplyWfh(int empId, DateOnly startDate, DateOnly endDate, decimal numberOfDays)
        {
            // Basic validations
            if (startDate > endDate)
                return LeaveValidationResult.Invalid("Invalid date range.");

            // Employee existence & active check
            var users = await _userManagementService.GetUserListAsync(userId: empId);
            var employee = users?.FirstOrDefault();
            if (employee == null || !(employee.IsActive ?? false))
                return LeaveValidationResult.Invalid("Employee is invalid or inactive.");

            // Work from home only for Full-Time employees
            if (!string.IsNullOrWhiteSpace(employee.EmpTypeName) &&
                !employee.EmpTypeName.Equals("Full Time", StringComparison.OrdinalIgnoreCase))
            {
                return LeaveValidationResult.Invalid("Work from home is only applicable for Full-Time employees.");
            }

            // Calculate expected days (inclusive)
            decimal expectedDays = (decimal)((endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1);

            if (numberOfDays != expectedDays)
                return LeaveValidationResult.Invalid("Number of days is incorrect.");

            // Overlap check with existing WFH transactions (Pending or Approved)
            var existingTxns = await _wfhTransactionService.GetWFHTransactionsByEmployeeIdAsync(empId);
            bool hasOverlap = (existingTxns ?? Enumerable.Empty<WfhTransactionDto>()).Any(w =>
                (w.Status == LeaveStatusConstants.Pending || w.Status == LeaveStatusConstants.Approved) &&
                !(endDate < w.FromDate || startDate > w.ToDate)
            );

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
            var txn = await _wfhTransactionService.GetWFHTransactionByIdAsync(wfhTransactionId);
            if (txn == null) return false;

            if (txn.Status != LeaveStatusConstants.Pending)
                return false;

            txn.Status = LeaveStatusConstants.Rejected;
            txn.StatusChangedBy = rejectedBy;
            txn.EditedBy = rejectedBy;
            txn.UpdatedAt = DateTime.UtcNow;

            await _wfhTransactionService.UpdateWFHTransactionAsync(txn);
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
    }
}
