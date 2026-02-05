using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <summary>
    /// Provides operations for managing approval workflows in employee offboarding.
    /// </summary>
    public class OffboardApprovalService : IOffboardApprovalService
    {
        private readonly IOffboardApprovalRepository _repository;
        private readonly IOffboardRepository _offboardingRepository;
        private readonly HRMSDbContext _context;
        private readonly IEmployeeOffboardingClearanceService _clearanceService;
        private readonly IOffboardStateService _offboardStateService;
        private readonly IUserManagementService _userManagementService;
        private readonly IOffboardingEmailService _offboardingEmailService;

        public OffboardApprovalService(
            IOffboardApprovalRepository repository,
            IOffboardRepository offboardingRepository,
            HRMSDbContext context,
            IEmployeeOffboardingClearanceService clearanceService,
            IOffboardStateService offboardStateService,
            IUserManagementService userManagementService,
            IOffboardingEmailService offboardingEmailService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _offboardingRepository = offboardingRepository ?? throw new ArgumentNullException(nameof(offboardingRepository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _clearanceService = clearanceService ?? throw new ArgumentNullException(nameof(clearanceService));
            _offboardStateService = offboardStateService ?? throw new ArgumentNullException(nameof(offboardStateService));
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
            _offboardingEmailService = offboardingEmailService ?? throw new ArgumentNullException(nameof(offboardingEmailService));
        }

        /// <inheritdoc />
        public async Task<bool> CreateApprovalWorkflowAsync(long offboardId, int reportingManagerId, int? hrId, int createdBy, string approvalType = OffboardConstants.ApprovalTypeOffboard)
        {
            try
            {
                AppLogger.Info($"[CreateApprovalWorkflowAsync] Started - OffboardId: {offboardId}, ReportingManagerId: {reportingManagerId}, HRId: {hrId}, ApprovalType: {approvalType}");

                // Validate approval type
                if (approvalType != OffboardConstants.ApprovalTypeOffboard && approvalType != OffboardConstants.ApprovalTypeRevoke)
                {
                    AppLogger.Warn($"[CreateApprovalWorkflowAsync] Invalid approval type - ApprovalType: {approvalType}");
                    throw new ArgumentException($"Invalid approval type. Allowed values are '{OffboardConstants.ApprovalTypeOffboard}' and '{OffboardConstants.ApprovalTypeRevoke}'.");
                }

                // Check if Offboarding exists
                var offboarding = await _offboardingRepository.GetByIdAsync(offboardId);
                if (offboarding == null || offboarding.OffboardId == 0)
                {
                    AppLogger.Warn($"[CreateApprovalWorkflowAsync] Offboarding not found - OffboardId: {offboardId}");
                    throw new ArgumentException("The offboarding request does not exist.");
                }

                // Validate status based on approval type
                var (isValidStatus, expectedStatus) = ValidateStatusForApprovalType(offboarding.OffboardingStatus, approvalType);
                if (!isValidStatus)
                {
                    AppLogger.Warn($"[CreateApprovalWorkflowAsync] Invalid offboarding status - OffboardId: {offboardId}, CurrentStatus: {offboarding.OffboardingStatus}, ExpectedStatus: {expectedStatus}, ApprovalType: {approvalType}");
                    throw new InvalidOperationException($"Cannot create {approvalType.ToLower()} approval workflow for this offboarding because it is in {offboarding.OffboardingStatus} state. Expected status: {expectedStatus}.");
                }

                // Check if Approval workflow already exists for this approval type
                var offboardingApprovals = await _repository.GetAllAsync(offboardId, approvalType: approvalType) ?? [];

                if (offboardingApprovals.Any())
                {
                    AppLogger.Warn($"[CreateApprovalWorkflowAsync] Approval workflow already exists - OffboardId: {offboardId}, ApprovalType: {approvalType}");
                    throw new InvalidOperationException($"{approvalType} approval workflow already exists for this offboarding.");
                }

                AppLogger.Info($"[CreateApprovalWorkflowAsync] Creating {approvalType} approval workflow - OffboardId: {offboardId}");

                // Determine the previous status for history
                var previousStatus = offboarding.OffboardingStatus;

                // Update offboarding status
                offboarding.OffboardingStatus = OffboardConstants.StateApprovalInProgress;

                // Use repository method to create workflow atomically
                var success = await _repository.CreateApprovalWorkflowWithOffboardUpdateAsync(
                    offboardId,
                    reportingManagerId,
                    hrId,
                    createdBy,
                    offboarding,
                    approvalType);

                if (success)
                {
                    AppLogger.Info($"[CreateApprovalWorkflowAsync] Successfully created {approvalType} approval workflow - OffboardId: {offboardId}");
                    // record history for state change to ApprovalInProgress (non-blocking)
                    try
                    {
                        var historyTitle = approvalType == OffboardConstants.ApprovalTypeRevoke
                            ? "Revoke Approval Workflow Created"
                            : "Approval Workflow Created";
                        var historyDescription = approvalType == OffboardConstants.ApprovalTypeRevoke
                            ? "Revoke approval workflow started"
                            : "Approval workflow started";
                        await _offboardStateService.TryCreateHistoryAsync(offboardId, previousStatus, OffboardConstants.StateApprovalInProgress, createdBy, historyTitle, historyDescription);
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[CreateApprovalWorkflowAsync] Failed to create history for OffboardId={offboardId}", ex);
                    }
                    // TODO: Notify the first approver (Reporting Manager)
                }

                return success;
            }
            catch (ArgumentException ex)
            {
                AppLogger.Error($"[CreateApprovalWorkflowAsync] Validation error - OffboardId: {offboardId}, ApprovalType: {approvalType}, Error: {ex.Message}", ex);
                throw;
            }
            catch (InvalidOperationException ex)
            {
                AppLogger.Error($"[CreateApprovalWorkflowAsync] Operation error - OffboardId: {offboardId}, ApprovalType: {approvalType}, Error: {ex.Message}", ex);
                throw;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[CreateApprovalWorkflowAsync] Unexpected error - OffboardId: {offboardId}, ApprovalType: {approvalType}", ex);
                throw new Exception("An unexpected error occurred while creating the approval workflow. Please try again later.", ex);
            }
        }

        public async Task<IEnumerable<OffboardApprovalDto>> GetApprovalsAsync(long? offboardId, ApprovalsQuery query)
        {
            return await _repository.GetAllAsync(offboardId, query.ApprovalId, query.ApproverId, query.Decision);
        }

        public async Task<bool> SubmitApprovalAsync(long offboardId, ApprovalRequestDto approvalRequestDto, int updatedBy)
        {
            AppLogger.Info($"[SubmitApprovalAsync] Started - OffboardId: {offboardId}, ApproverId: {approvalRequestDto.ApproverId}, ApproverRole: {approvalRequestDto.ApproverRole}, Decision: {approvalRequestDto.Decision}");

            try
            {
                // 1. Validate offboarding exists and is in correct state
                AppLogger.Info($"[SubmitApprovalAsync] Step 1: Validating offboarding record - OffboardId: {offboardId}");
                var offboarding = await _offboardingRepository.GetByIdAsync(offboardId);

                if (offboarding == null || offboarding.OffboardId == 0)
                {
                    AppLogger.Warn($"[SubmitApprovalAsync] Offboarding not found - OffboardId: {offboardId}");
                    throw new ArgumentException("The offboarding request does not exist.");
                }

                if (offboarding.OffboardingStatus != OffboardConstants.StateApprovalInProgress)
                {
                    AppLogger.Warn($"[SubmitApprovalAsync] Invalid offboarding status - OffboardId: {offboardId}, CurrentStatus: {offboarding.OffboardingStatus}, ExpectedStatus: {OffboardConstants.StateApprovalInProgress}");
                    throw new InvalidOperationException($"Cannot submit approval. The offboarding request is currently in '{offboarding.OffboardingStatus}' state and not awaiting approval.");
                }

                // 2. Get all approvals for this offboarding
                AppLogger.Info($"[SubmitApprovalAsync] Step 2: Retrieving approval workflow - OffboardId: {offboardId}");
                var offboardApprovals = (await _repository.GetAllAsync(offboardId)).ToList();

                if (!offboardApprovals.Any())
                {
                    AppLogger.Warn($"[SubmitApprovalAsync] No approval workflow found - OffboardId: {offboardId}");
                    throw new InvalidOperationException("No approval workflow found for this offboarding request.");
                }

                AppLogger.Info($"[SubmitApprovalAsync] Found {offboardApprovals.Count} approval records for OffboardId: {offboardId}");

                // 3. Find the specific approval record for the current approver
                AppLogger.Info($"[SubmitApprovalAsync] Step 3: Validating approver authorization - ApproverId: {approvalRequestDto.ApproverId}, Role: {approvalRequestDto.ApproverRole}");
                
                // Role-based matching: HR can have null ApproverId, Manager must have ApproverId
                var currentApproval = approvalRequestDto.ApproverRole == OffboardConstants.RoleHR
                    ? offboardApprovals.FirstOrDefault(a => a.ApproverRole == OffboardConstants.RoleHR)
                    : offboardApprovals.FirstOrDefault(a =>
                        a.ApproverId == approvalRequestDto.ApproverId &&
                        a.ApproverRole == approvalRequestDto.ApproverRole);

                if (currentApproval == null)
                {
                    AppLogger.Warn($"[SubmitApprovalAsync] Approver not found in workflow - ApproverId: {approvalRequestDto.ApproverId}, Role: {approvalRequestDto.ApproverRole}, OffboardId: {offboardId}");
                    throw new InvalidOperationException("You are not authorized to approve this offboarding request.");
                }

                if (currentApproval.Decision != OffboardConstants.DecisionPending)
                {
                    AppLogger.Warn($"[SubmitApprovalAsync] Approval already decided - ApprovalId: {currentApproval.ApprovalId}, CurrentDecision: {currentApproval.Decision}, OffboardId: {offboardId}");
                    throw new InvalidOperationException($"This approval has already been {currentApproval.Decision.ToLower()} and cannot be modified.");
                }

                // 4. Validate the ApproverRole matches one of the expected roles
                AppLogger.Info($"[SubmitApprovalAsync] Step 4: Validating approver role - Role: {approvalRequestDto.ApproverRole}");
                if (approvalRequestDto.ApproverRole != OffboardConstants.RoleManager &&
                    approvalRequestDto.ApproverRole != OffboardConstants.RoleHR)
                {
                    AppLogger.Warn($"[SubmitApprovalAsync] Invalid approver role - Role: {approvalRequestDto.ApproverRole}, ExpectedRoles: {OffboardConstants.RoleManager}/{OffboardConstants.RoleHR}");
                    throw new ArgumentException("Invalid approver role. Only Manager or HR can approve offboarding requests.");
                }

                // 5. Update the approval record with the decision
                AppLogger.Info($"[SubmitApprovalAsync] Step 5: Updating approval record - ApprovalId: {currentApproval.ApprovalId}, Decision: {approvalRequestDto.Decision}");
                if(currentApproval.ApproverId == null && approvalRequestDto.ApproverId.HasValue && approvalRequestDto.ApproverRole == OffboardConstants.RoleHR) {
                    currentApproval.ApproverId = approvalRequestDto.ApproverId;
                }
                currentApproval.Decision = approvalRequestDto.Decision;
                currentApproval.Feedback = approvalRequestDto.Feedback;
                currentApproval.DecidedAt = DateTime.UtcNow;
                currentApproval.EditedBy = updatedBy;
                currentApproval.UpdatedAt = DateTime.UtcNow;

                var updateResult = await _repository.UpdateEmployeeApprovalAsync(currentApproval);
                AppLogger.Info($"[SubmitApprovalAsync] Approval record updated successfully - ApprovalId: {currentApproval.ApprovalId}, Updated Decision: {updateResult.Decision}");

                // 6. Prepare offboarding update
                AppLogger.Info($"[SubmitApprovalAsync] Step 6: Preparing offboarding update - OffboardId: {offboardId}");
                bool needsOffboardingUpdate = false;
                var offboardingUpdateDto = new EmployeeOffboardDto
                {
                    OffboardId = offboarding.OffboardId,
                    EmpId = offboarding.EmpId,
                    CompanyId = offboarding.CompanyId,
                    ResignationDate = offboarding.ResignationDate,
                    ExitTypeId = offboarding.ExitTypeId,
                    ExitReasonId = offboarding.ExitReasonId,
                    EmployeeRemarks = offboarding.EmployeeRemarks,
                    PersonalEmail = offboarding.PersonalEmail,
                    PersonalNumber = offboarding.PersonalNumber,
                    RequestedEndDate = offboarding.RequestedEndDate,
                    NoticeDays = offboarding.NoticeDays,
                    EmploymentEndDate = offboarding.EmploymentEndDate,
                    EmploymentEndDateChangedBy = offboarding.EmploymentEndDateChangedBy,
                    IsNoticeWaived = offboarding.IsNoticeWaived,
                    IsNoticeWaivedChangedBy = offboarding.IsNoticeWaivedChangedBy,
                    OffboardingStatus = offboarding.OffboardingStatus,
                    RelievingLetterUrl = offboarding.RelievingLetterUrl,
                    RelievingLetterSentAt = offboarding.RelievingLetterSentAt,
                    RelievingLetterSentBy = offboarding.RelievingLetterSentBy,
                    IsActive = offboarding.IsActive,
                    CreatedBy = offboarding.CreatedBy,
                    EditedBy = updatedBy,
                    UpdatedAt = DateTime.UtcNow,
                    AuditId = offboarding.AuditId
                };

                // 7. Update EmploymentEndDate if provided
                if (approvalRequestDto.EmploymentEndDate.HasValue)
                {
                    if (offboarding.EmploymentEndDate != approvalRequestDto.EmploymentEndDate.Value)
                    {
                        AppLogger.Info($"[SubmitApprovalAsync] Step 7: Updating EmploymentEndDate - Old: {offboarding.EmploymentEndDate}, New: {approvalRequestDto.EmploymentEndDate.Value}, OffboardId: {offboardId}");
                        offboardingUpdateDto.EmploymentEndDate = approvalRequestDto.EmploymentEndDate.Value;
                        offboardingUpdateDto.EmploymentEndDateChangedBy = updatedBy;
                        needsOffboardingUpdate = true;
                    }
                }

                // 8. Update IsNoticeWaived if provided
                if (approvalRequestDto.IsNoticeWaived.HasValue)
                {
                    if (offboarding.IsNoticeWaived != approvalRequestDto.IsNoticeWaived.Value)
                    {
                        AppLogger.Info($"[SubmitApprovalAsync] Step 8: Updating IsNoticeWaived - Old: {offboarding.IsNoticeWaived}, New: {approvalRequestDto.IsNoticeWaived.Value}, OffboardId: {offboardId}");
                        offboardingUpdateDto.IsNoticeWaived = approvalRequestDto.IsNoticeWaived.Value;
                        offboardingUpdateDto.IsNoticeWaivedChangedBy = updatedBy;
                        needsOffboardingUpdate = true;
                    }
                }

                // 9 & 10. Check final status based on all approvals
                AppLogger.Info($"[SubmitApprovalAsync] Steps 9-10: Checking approval workflow completion - OffboardId: {offboardId}");
                var allApprovals = (await _repository.GetAllAsync(offboardId)).ToList();

                var approvedCount = allApprovals.Count(a => a.Decision == OffboardConstants.DecisionApproved);
                var rejectedCount = allApprovals.Count(a => a.Decision == OffboardConstants.DecisionRejected);
                var totalApprovals = allApprovals.Count;
                var pendingCount = allApprovals.Count(a => a.Decision == OffboardConstants.DecisionPending);

                AppLogger.Info($"[SubmitApprovalAsync] Approval Status - Total: {totalApprovals}, Approved: {approvedCount}, Rejected: {rejectedCount}, Pending: {pendingCount}, OffboardId: {offboardId}");

                // If any approval is rejected, move to Rejected state
                if (rejectedCount > 0 && pendingCount == 0)
                {
                    AppLogger.Info($"[SubmitApprovalAsync] Offboarding rejected - RejectedCount: {rejectedCount}, OffboardId: {offboardId}");
                    offboardingUpdateDto.OffboardingStatus = OffboardConstants.StateRejected;
                    needsOffboardingUpdate = true;
                }
                // If all approvals are approved, move to Approved state
                else if (approvedCount == totalApprovals && pendingCount == 0)
                {
                    AppLogger.Info($"[SubmitApprovalAsync] All approvals completed - Moving to Approved state, OffboardId: {offboardId}");
                    offboardingUpdateDto.OffboardingStatus = OffboardConstants.StateApproved;
                    needsOffboardingUpdate = true;
                }
                else
                {
                    AppLogger.Info($"[SubmitApprovalAsync] Approval workflow still pending - PendingCount: {pendingCount}, OffboardId: {offboardId}");
                }

                // 11. Update offboarding if any changes were made
                if (needsOffboardingUpdate)
                {
                    AppLogger.Info($"[SubmitApprovalAsync] Step 11: Updating offboarding record - OffboardId: {offboardId}, NewStatus: {offboardingUpdateDto.OffboardingStatus}");
                    EmployeeOffboardDto? updatedOffboarding = await _offboardingRepository.UpdateEmployeeOffboardAsync(offboardingUpdateDto);

                    // record history for status change (non-blocking)
                    try
                    {
                        if (!string.Equals(offboarding.OffboardingStatus, offboardingUpdateDto.OffboardingStatus, StringComparison.OrdinalIgnoreCase))
                        {
                            _ = _offboardStateService.TryCreateHistoryAsync(offboardId, offboarding.OffboardingStatus, offboardingUpdateDto.OffboardingStatus, updatedBy, "Approval Decision", $"Status changed to {offboardingUpdateDto.OffboardingStatus}");
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[SubmitApprovalAsync] Failed to create state history for OffboardId={offboardId}", ex);
                    }

                    // Try to trigger InitiateOffboardingClearanceAsync if status is Approved
                    if (updatedOffboarding?.OffboardingStatus == OffboardConstants.StateApproved)
                    {
                        AppLogger.Info($"[SubmitApprovalAsync] Initiating offboarding clearance process - OffboardId: {offboardId}");
                        try
                        {
                            var clearanceTypeIds = await _context.ClearanceTypes
                                .Where(x => x.IsActive)
                                .Select(x => x.ClearanceTypeId)
                                .ToListAsync();

                            foreach (var clearanceTypeId in clearanceTypeIds)
                            {
                                await _clearanceService.InitiateOffboardingClearanceAsync(offboardId, clearanceTypeId, updatedBy);
                            }

                            AppLogger.Info($"[SubmitApprovalAsync] Offboarding clearance process initiated successfully - OffboardId: {offboardId}");
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[SubmitApprovalAsync] Failed to initiate offboarding clearance - OffboardId: {offboardId}", ex);
                        }
                    }

                    AppLogger.Info($"[SubmitApprovalAsync] Offboarding record updated successfully - OffboardId: {offboardId}");

                    // Notify employee of final approval decision (non-blocking)
                    try
                    {
                        if (string.Equals(updatedOffboarding?.OffboardingStatus, OffboardConstants.StateApproved, StringComparison.OrdinalIgnoreCase))
                        {
                            var approvalType = currentApproval?.ApprovalType ?? OffboardConstants.ApprovalTypeOffboard;
                            await _offboardingEmailService.SendApprovalDecisionAsync(offboardId, approvalType, OffboardConstants.DecisionApproved, updatedBy, approvalRequestDto.Feedback);
                        }
                        else if (string.Equals(updatedOffboarding?.OffboardingStatus, OffboardConstants.StateRejected, StringComparison.OrdinalIgnoreCase))
                        {
                            var approvalType = currentApproval?.ApprovalType ?? OffboardConstants.ApprovalTypeOffboard;
                            await _offboardingEmailService.SendApprovalDecisionAsync(offboardId, approvalType, OffboardConstants.DecisionRejected, updatedBy, approvalRequestDto.Feedback);
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[SubmitApprovalAsync] Failed to send approval decision email - OffboardId={offboardId}", ex);
                    }
                }
                else
                {
                    AppLogger.Info($"[SubmitApprovalAsync] No offboarding updates needed - OffboardId: {offboardId}");
                }

                AppLogger.Info($"[SubmitApprovalAsync] Transaction committed successfully - OffboardId: {offboardId}, FinalStatus: {offboardingUpdateDto.OffboardingStatus}");

                return true;
            }
            catch (ArgumentException ex)
            {
                AppLogger.Error($"[SubmitApprovalAsync] Validation error - OffboardId: {offboardId}, ApproverId: {approvalRequestDto.ApproverId}, Error: {ex.Message}", ex);
                throw;
            }
            catch (InvalidOperationException ex)
            {
                AppLogger.Error($"[SubmitApprovalAsync] Operation error - OffboardId: {offboardId}, ApproverId: {approvalRequestDto.ApproverId}, Error: {ex.Message}", ex);
                throw;
            }
            catch (DbUpdateException ex)
            {
                AppLogger.Error($"[SubmitApprovalAsync] Database update failed - OffboardId: {offboardId}, ApproverId: {approvalRequestDto.ApproverId}", ex);
                throw new Exception("Failed to save approval decision. Please try again later.", ex);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[SubmitApprovalAsync] Unexpected error - OffboardId: {offboardId}, ApproverId: {approvalRequestDto.ApproverId}", ex);
                throw new Exception("An unexpected error occurred while processing your approval. Please contact support if the issue persists.", ex);
            }
        }

        public async Task<IEnumerable<ApprovalListItemDto>> GetPendingApprovalsForUserAsync(int userId, string? approvalType = null, string? status = null, string? searchTerm = null)
        {
            // If status is provided, filter by it; otherwise return all records by default
            string? decisionFilter = string.IsNullOrWhiteSpace(status) ? null : status;
            var approvals = (await _repository.GetAllAsync(null, null, userId, decisionFilter, approvalType)).ToList();

            // If the user has no specific approval records, return all approvals within the user's company
            if (!approvals.Any())
            {
                try
                {
                    var users = (await _userManagementService.GetUserListAsync(null, null, userId)).ToList();
                    var currentUser = users.FirstOrDefault();
                    if (currentUser != null)
                    {
                        var companyId = currentUser.CompanyId;

                        // get all approvals (respecting approvalType filter if provided)
                        var allApprovals = (await _repository.GetAllAsync(null, null, null, null, approvalType)).ToList();
                        var companyApprovals = new List<OffboardApprovalDto>();

                        foreach (var approval in allApprovals)
                        {
                            var offboard = await _offboardingRepository.GetByIdAsync(approval.OffboardId);
                            if (offboard != null && offboard.CompanyId == companyId)
                            {
                                companyApprovals.Add(approval);
                            }
                        }

                        approvals = companyApprovals;
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[GetPendingApprovalsForUserAsync] Failed to load company approvals for user {userId}", ex);
                }
            }

            var result = new List<ApprovalListItemDto>();

            foreach (var approval in approvals)
            {
                var offboard = await _offboardingRepository.GetByIdAsync(approval.OffboardId);
                if (offboard == null) continue;

                // Fetch employee details
                UserDto? employee = (await _userManagementService.GetUserListAsync(userId: offboard.EmpId)).FirstOrDefault();

                result.Add(new ApprovalListItemDto
                {
                    OffboardId = offboard.OffboardId,
                    EmpCode = employee?.EmployeeCode ?? string.Empty,
                    EmployeeName = employee?.UserName ?? offboard.EmpName ?? string.Empty,
                    Department = employee?.DepartmentName ?? string.Empty,
                    Role = employee?.Designation ?? string.Empty,
                    ResignationDate = offboard.ResignationDate.ToDateTime(TimeOnly.MinValue),
                    LastWorkingDay = offboard.EmploymentEndDate.ToDateTime(TimeOnly.MinValue),
                    RequestedEndDate = offboard.RequestedEndDate.HasValue ? offboard.RequestedEndDate.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                    NoticeDays = offboard.NoticeDays,
                    Reason = offboard.ExitReasonName ?? string.Empty,
                    Feedback = approval.Feedback,
                    Status = approval.Decision ?? string.Empty
                });
            }

            // Filter by searchTerm if provided
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLowerInvariant();
                result = result.Where(x =>
                    (!string.IsNullOrEmpty(x.EmployeeName) && x.EmployeeName.ToLowerInvariant().Contains(term)) ||
                    (!string.IsNullOrEmpty(x.EmpCode) && x.EmpCode.ToLowerInvariant().Contains(term)) ||
                    (!string.IsNullOrEmpty(x.Department) && x.Department.ToLowerInvariant().Contains(term)) ||
                    (!string.IsNullOrEmpty(x.Role) && x.Role.ToLowerInvariant().Contains(term))
                ).ToList();
            }

            return result;
        }

        /// <summary>
        /// Validates if the current offboarding status is valid for the given approval type.
        /// </summary>
        /// <param name="currentStatus">The current offboarding status.</param>
        /// <param name="approvalType">The type of approval being created.</param>
        /// <returns>A tuple indicating if the status is valid and the expected status.</returns>
        private static (bool IsValid, string ExpectedStatus) ValidateStatusForApprovalType(string? currentStatus, string approvalType)
        {
            return approvalType switch
            {
                OffboardConstants.ApprovalTypeOffboard => (currentStatus == OffboardConstants.StateInitiated, OffboardConstants.StateInitiated),
                OffboardConstants.ApprovalTypeRevoke => (currentStatus == OffboardConstants.StateInitiated ||
                                                         currentStatus == OffboardConstants.StateApproved ||
                                                         currentStatus == OffboardConstants.StateClearancePending ||
                                                         currentStatus == OffboardConstants.StateClearanceDone ||
                                                         currentStatus == OffboardConstants.StateExitInterviewPending,
                                                         $"{OffboardConstants.StateInitiated}, {OffboardConstants.StateApproved}, {OffboardConstants.StateClearancePending}, {OffboardConstants.StateClearanceDone}, or {OffboardConstants.StateExitInterviewPending}"),
                _ => (false, "Unknown")
            };
        }
    }
}