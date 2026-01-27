using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class OffboardApprovalService : IOffboardApprovalService
    {
        private readonly IOffboardApprovalRepository _repository;
        private readonly IOffboardRepository _offboardingRepository;
        private readonly HRMSDbContext _context;
        private readonly IEmployeeOffboardingClearanceService _clearanceService;
        private readonly IOffboardStateService _offboardStateService;

        public OffboardApprovalService(
            IOffboardApprovalRepository repository,
            IOffboardRepository offboardingRepository,
            HRMSDbContext context,
            IEmployeeOffboardingClearanceService clearanceService,
            IOffboardStateService offboardStateService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _offboardingRepository = offboardingRepository ?? throw new ArgumentNullException(nameof(offboardingRepository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _clearanceService = clearanceService ?? throw new ArgumentNullException(nameof(clearanceService));
            _offboardStateService = offboardStateService ?? throw new ArgumentNullException(nameof(offboardStateService));
        }

        public async Task<bool> CreateApprovalWorkflowAsync(long offboardId, int reportingManagerId, int hrId, int createdBy)
        {
            try
            {
                AppLogger.Info($"[CreateApprovalWorkflowAsync] Started - OffboardId: {offboardId}, ReportingManagerId: {reportingManagerId}, HRId: {hrId}");

                // Check if Offboarding exists
                var offboarding = await _offboardingRepository.GetByIdAsync(offboardId);
                if (offboarding == null || offboarding.OffboardId == 0)
                {
                    AppLogger.Warn($"[CreateApprovalWorkflowAsync] Offboarding not found - OffboardId: {offboardId}");
                    throw new ArgumentException("The offboarding request does not exist.");
                }

                if (offboarding.OffboardingStatus != OffboardConstants.StateInitiated)
                {
                    AppLogger.Warn($"[CreateApprovalWorkflowAsync] Invalid offboarding status - OffboardId: {offboardId}, CurrentStatus: {offboarding.OffboardingStatus}");
                    throw new InvalidOperationException($"Cannot create approval workflow for this offboarding because it is in {offboarding.OffboardingStatus} state.");
                }

                // Check if Approval workflow already exists
                var offboardingApprovals = await _repository.GetAllAsync(offboardId) ?? [];

                if (offboardingApprovals.Any())
                {
                    AppLogger.Warn($"[CreateApprovalWorkflowAsync] Approval workflow already exists - OffboardId: {offboardId}");
                    throw new InvalidOperationException("Approval workflow already exists for this offboarding.");
                }

                AppLogger.Info($"[CreateApprovalWorkflowAsync] Creating approval workflow - OffboardId: {offboardId}");

                // Update offboarding status
                offboarding.OffboardingStatus = OffboardConstants.StateApprovalInProgress;

                // Use repository method to create workflow atomically
                var success = await _repository.CreateApprovalWorkflowWithOffboardUpdateAsync(
                    offboardId, 
                    reportingManagerId, 
                    hrId, 
                    createdBy, 
                    offboarding);

                if (success)
                {
                    AppLogger.Info($"[CreateApprovalWorkflowAsync] Successfully created approval workflow - OffboardId: {offboardId}");
                    // record history for state change to ApprovalInProgress (non-blocking)
                    try
                    {
                        _ = _offboardStateService.TryCreateHistoryAsync(offboardId, OffboardConstants.StateInitiated, OffboardConstants.StateApprovalInProgress, createdBy, "Approval Workflow Created", "Approval workflow started");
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
                AppLogger.Error($"[CreateApprovalWorkflowAsync] Validation error - OffboardId: {offboardId}, Error: {ex.Message}", ex);
                throw;
            }
            catch (InvalidOperationException ex)
            {
                AppLogger.Error($"[CreateApprovalWorkflowAsync] Operation error - OffboardId: {offboardId}, Error: {ex.Message}", ex);
                throw;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[CreateApprovalWorkflowAsync] Unexpected error - OffboardId: {offboardId}", ex);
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
                var currentApproval = offboardApprovals.FirstOrDefault(a => 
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
    }
}