using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Shared;
using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_Application.Services.Shared
{
    /// <summary>
    /// Service for resolving conflicts between Leave and WFH requests.
    /// This breaks the circular dependency between LeaveManagerService and WfhManagerService.
    /// </summary>
    public class ConflictResolutionService : IConflictResolutionService
    {
        private readonly ILeaveTransactionService _leaveTransactionService;
        private readonly IWfhTransactionService _wfhTransactionService;
        private readonly ILeaveEntitlementService _leaveEntitlementService;
        private readonly IWfhBalanceService _wfhBalanceService;
        private readonly IWfhNotificationService _wfhNotificationService;
        private readonly IWfhEmailService _wfhEmailService;

        public ConflictResolutionService(
            ILeaveTransactionService leaveTransactionService,
            IWfhTransactionService wfhTransactionService,
            ILeaveEntitlementService leaveEntitlementService,
            IWfhBalanceService wfhBalanceService,
            IWfhNotificationService wfhNotificationService,
            IWfhEmailService wfhEmailService)
        {
            _leaveTransactionService = leaveTransactionService ?? throw new ArgumentNullException(nameof(leaveTransactionService));
            _wfhTransactionService = wfhTransactionService ?? throw new ArgumentNullException(nameof(wfhTransactionService));
            _leaveEntitlementService = leaveEntitlementService ?? throw new ArgumentNullException(nameof(leaveEntitlementService));
            _wfhBalanceService = wfhBalanceService ?? throw new ArgumentNullException(nameof(wfhBalanceService));
            _wfhNotificationService = wfhNotificationService ?? throw new ArgumentNullException(nameof(wfhNotificationService));
            _wfhEmailService = wfhEmailService ?? throw new ArgumentNullException(nameof(wfhEmailService));
        }

        /// <inheritdoc />
        public async Task<int> RevokeConflictingLeavesAsync(long wfhTransactionId, int empId, DateOnly fromDate, DateOnly toDate, int revokedBy)
        {
            AppLogger.Info($"RevokeConflictingLeavesAsync started for WfhTransactionId: {wfhTransactionId}, EmpId: {empId}");
            try
            {
                var existingLeaveRequests = await _leaveTransactionService.GetLeaveTransactionsByEmployeeIdAsync(empId);
                var overlappingApprovedLeaves = existingLeaveRequests.Where(leave =>
                    leave.LeaveStatus == LeaveStatusConstants.Approved &&
                    fromDate <= leave.ToDate &&
                    toDate >= leave.FromDate
                ).ToList();

                if (!overlappingApprovedLeaves.Any())
                {
                    AppLogger.Info($"No overlapping leaves found for WfhTransactionId: {wfhTransactionId}");
                    return 0;
                }

                AppLogger.Info($"Found {overlappingApprovedLeaves.Count} overlapping Leave request(s) for WfhTransactionId: {wfhTransactionId}");
                int revokedCount = 0;

                foreach (var leaveRequest in overlappingApprovedLeaves)
                {
                    try
                    {
                        AppLogger.Info($"Revoking Leave request {leaveRequest.LeaveTransactionId} (Period: {leaveRequest.FromDate} to {leaveRequest.ToDate}, Days: {leaveRequest.NumberOfDays})");

                        // Update leave status to Revoked
                        leaveRequest.LeaveStatus = LeaveStatusConstants.Revoked;
                        leaveRequest.StatusChangedBy = revokedBy;
                        leaveRequest.EditedBy = revokedBy;
                        leaveRequest.UpdatedAt = DateTime.UtcNow;
                        leaveRequest.IsRead = true;
                        leaveRequest.Remarks = $"Automatically revoked due to approved WFH request (WFH Transaction ID: {wfhTransactionId})";

                        await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveRequest);

                        // Restore leave entitlement balance
                        var leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                            leaveRequest.EmpId,
                            leaveTypeId: leaveRequest.LeaveTypeId
                        );
                        var entitlement = leaveEntitlements?.FirstOrDefault(le =>
                            le.Year == DateTime.UtcNow.Year &&
                            le.LeaveTypeId == leaveRequest.LeaveTypeId
                        );

                        if (entitlement != null)
                        {
                            entitlement.TotalUsed -= leaveRequest.NumberOfDays;
                            entitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(entitlement);
                            entitlement.EditedBy = revokedBy;
                            entitlement.UpdatedAt = DateTime.UtcNow;
                            await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);
                            AppLogger.Info($"Leave balance restored for EmpId: {leaveRequest.EmpId}. Days restored: {leaveRequest.NumberOfDays}");
                        }

                        revokedCount++;
                        AppLogger.Info($"Successfully revoked Leave request {leaveRequest.LeaveTransactionId}");
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"Failed to revoke Leave request {leaveRequest.LeaveTransactionId}: {ex.Message}", ex);
                        throw new InvalidOperationException(
                            $"Failed to revoke conflicting leave request {leaveRequest.LeaveTransactionId}. " +
                            $"Error: {ex.Message}", ex
                        );
                    }
                }

                AppLogger.Info($"RevokeConflictingLeavesAsync completed. Total revoked: {revokedCount}");
                return revokedCount;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in RevokeConflictingLeavesAsync: {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<int> RevokeConflictingWfhAsync(long leaveTransactionId, int empId, DateOnly fromDate, DateOnly toDate, int revokedBy)
        {
            AppLogger.Info($"RevokeConflictingWfhAsync started for LeaveTransactionId: {leaveTransactionId}, EmpId: {empId}");
            try
            {
                var currentYear = (short)DateTime.UtcNow.Year;
                var existingWfhRequests = await _wfhTransactionService.GetWFHTransactionsByEmployeeIdAsync(empId);
                var overlappingApprovedWfh = existingWfhRequests.Where(wfh =>
                    wfh.Status == LeaveStatusConstants.Approved &&
                    fromDate <= wfh.ToDate &&
                    toDate >= wfh.FromDate
                ).ToList();

                if (!overlappingApprovedWfh.Any())
                {
                    AppLogger.Info($"No overlapping WFH requests found for LeaveTransactionId: {leaveTransactionId}");
                    return 0;
                }

                AppLogger.Info($"Found {overlappingApprovedWfh.Count} overlapping WFH request(s) for LeaveTransactionId: {leaveTransactionId}");
                int revokedCount = 0;

                foreach (var wfhRequest in overlappingApprovedWfh)
                {
                    try
                    {
                        AppLogger.Info($"Revoking WFH request {wfhRequest.WfhTransactionId} (Period: {wfhRequest.FromDate} to {wfhRequest.ToDate}, Days: {wfhRequest.NumberOfDays})");

                        // Update WFH status to Revoked
                        wfhRequest.Status = LeaveStatusConstants.Revoked;
                        wfhRequest.StatusChangedBy = revokedBy;
                        wfhRequest.EditedBy = revokedBy;
                        wfhRequest.UpdatedAt = DateTime.UtcNow;
                        wfhRequest.IsRead = true;
                        wfhRequest.Remarks = $"Automatically revoked due to approved leave request (Leave Transaction ID: {leaveTransactionId})";

                        var updatedWfhTransaction = await _wfhTransactionService.UpdateWFHTransactionAsync(wfhRequest);

                        // Restore WFH balance
                        var wfhBalances = await _wfhBalanceService.GetWfhBalanceAsync(empId: wfhRequest.EmpId, year: currentYear);
                        var wfhBalance = wfhBalances?.FirstOrDefault();

                        if (wfhBalance != null)
                        {
                            wfhBalance.Balance += wfhRequest.NumberOfDays;
                            wfhBalance.WfhUsedInMonth -= wfhRequest.NumberOfDays;
                            wfhBalance.WfhUsedInYear -= wfhRequest.NumberOfDays;
                            wfhBalance.LastUpdatedAt = DateTime.UtcNow;
                            await _wfhBalanceService.UpdateWfhBalanceAsync(wfhBalance);
                            AppLogger.Info($"WFH balance restored for EmpId: {wfhRequest.EmpId}. Days restored: {wfhRequest.NumberOfDays}");
                        }

                        // Send specialized override notifications
                        await _wfhNotificationService.NotifyWfhOverriddenByLeave(updatedWfhTransaction, leaveTransactionId);
                        await _wfhEmailService.SendResponse(updatedWfhTransaction);

                        revokedCount++;
                        AppLogger.Info($"Successfully revoked WFH request {wfhRequest.WfhTransactionId}");
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"Failed to revoke WFH request {wfhRequest.WfhTransactionId}: {ex.Message}", ex);
                        throw new InvalidOperationException(
                            $"Failed to revoke conflicting WFH request {wfhRequest.WfhTransactionId}. " +
                            $"Error: {ex.Message}", ex
                        );
                    }
                }

                AppLogger.Info($"RevokeConflictingWfhAsync completed. Total revoked: {revokedCount}");
                return revokedCount;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in RevokeConflictingWfhAsync: {ex.Message}", ex);
                throw;
            }
        }
    }
}
