using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class OffboardApprovalService : IOffboardApprovalService
    {
        private readonly IOffboardApprovalRepository _repository;
        private readonly IOffboardRepository _offboardingRepository;
        private readonly INoticePeriodService _noticePeriodService;

        public OffboardApprovalService(IOffboardApprovalRepository repository, IOffboardRepository offboardingRepository, INoticePeriodService noticePeriodService)
        {
            _repository = repository;
            _offboardingRepository = offboardingRepository;
            _noticePeriodService = noticePeriodService;
        }

        public async Task<bool> CreateApprovalWorkflowAsync(long offboardId, int reportingMangerId, int hrId, int createdBy)
        {
            // Check if Offboarding exists
            var offboarding = await _offboardingRepository.GetByIdAsync(offboardId) ?? new();
            if (offboarding.OffboardId != 0 && offboarding.OffboardingStatus != OffboardConstants.StateInitiated)
            {
                throw new InvalidOperationException($"Cannot create approval workflow for this offboarding because it is in {offboarding.OffboardingStatus} state.");
            }

            // Check if Approval workflow already exists
            var offboardingApprovals = await _repository.GetAllAsync(offboardId) ?? [];

            if (offboardingApprovals.Any())
            {
                throw new InvalidOperationException("Approval workflow already exists for this offboarding.");
            }

            // Create Approval for Reporting Manager, HR as per requirement
            var offboardApprovalL1 = new OffboardApprovalDto
            {
                OffboardId = offboardId,
                ApproverId = reportingMangerId,
                ApproverRole = OffboardConstants.RoleManager,
                Decision = OffboardConstants.DecisionPending,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            var offboardApprovalL2 = new OffboardApprovalDto
            {
                OffboardId = offboardId,
                ApproverId = hrId,
                ApproverRole = OffboardConstants.RoleHR,
                Decision = OffboardConstants.DecisionPending,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.CreateOffboardApprovalAsync(offboardApprovalL1);
            await _repository.CreateOffboardApprovalAsync(offboardApprovalL2);
            return true;
        }

        public async Task<IEnumerable<OffboardApprovalDto>> GetApprovalsAsync(long? offboardId, ApprovalsQuery query)
        {
            return await _repository.GetAllAsync(offboardId, query.ApprovalId, query.ApproverId, query.Decision);
        }

        public async Task<bool> SubmitApprovalAsync(long offboardId, ApprovalRequestDto approvalRequestDto, int updatedBy)
        {
            try
            {
                // 1. Validate offboarding exists and is in correct state
                var offboarding = await _offboardingRepository.GetByIdAsync(offboardId);
                
                if (offboarding == null || offboarding.OffboardId == 0)
                {
                    throw new ArgumentException($"Offboarding does not exist.");
                }

                if (offboarding.OffboardingStatus != OffboardConstants.StateUnderApproval)
                {
                    throw new InvalidOperationException($"Cannot submit approval for this offboarding because it is in '{offboarding.OffboardingStatus}' state. Expected state: '{OffboardConstants.StateUnderApproval}'.");
                }

                // 2. Get all approvals for this offboarding
                var offboardApprovals = (await _repository.GetAllAsync(offboardId)).ToList();
                
                if (!offboardApprovals.Any())
                {
                    throw new InvalidOperationException($"No approval workflow found for this offboarding");
                }

                // 3. Find the specific approval record for the current approver
                var currentApproval = offboardApprovals.FirstOrDefault(a => 
                    a.ApproverId == approvalRequestDto.ApproverId && 
                    a.ApproverRole == approvalRequestDto.ApproverRole);

                if (currentApproval == null)
                {
                    throw new InvalidOperationException($"No approval record found for this Approver with role '{approvalRequestDto.ApproverRole}'.");
                }

                if (currentApproval.Decision != OffboardConstants.DecisionPending)
                {
                    throw new InvalidOperationException($"This approval has already been {currentApproval.Decision.ToLower()}. Cannot modify the decision.");
                }

                // 4. Validate the ApproverRole matches one of the expected roles
                if (approvalRequestDto.ApproverRole != OffboardConstants.RoleManager && 
                    approvalRequestDto.ApproverRole != OffboardConstants.RoleHR)
                {
                    throw new ArgumentException($"Invalid approver role '{approvalRequestDto.ApproverRole}'. Expected '{OffboardConstants.RoleManager}' or '{OffboardConstants.RoleHR}'.");
                }

                // 5. Update the approval record with the decision
                currentApproval.Decision = approvalRequestDto.Decision;
                currentApproval.Feedback = approvalRequestDto.Feedback;
                currentApproval.DecidedAt = DateTime.UtcNow;
                currentApproval.EditedBy = updatedBy;
                currentApproval.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateEmployeeApprovalAsync(currentApproval);

                // 6. Prepare offboarding update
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
                        offboardingUpdateDto.IsNoticeWaived = approvalRequestDto.IsNoticeWaived.Value;
                        offboardingUpdateDto.IsNoticeWaivedChangedBy = updatedBy;
                        needsOffboardingUpdate = true;
                    }
                }

                // 9 & 10. Check final status based on all approvals
                // Refresh approvals to get latest state
                var allApprovals = (await _repository.GetAllAsync(offboardId)).ToList();

                var approvedCount = allApprovals.Count(a => a.Decision == OffboardConstants.DecisionApproved);
                var rejectedCount = allApprovals.Count(a => a.Decision == OffboardConstants.DecisionRejected);
                var totalApprovals = allApprovals.Count;
                var pendingCount = allApprovals.Count(a => a.Decision == OffboardConstants.DecisionPending);

                // If any approval is rejected, move to Rejected state
                if (rejectedCount > 0 && pendingCount == 0)
                {
                    offboardingUpdateDto.OffboardingStatus = OffboardConstants.StateRejected;
                    needsOffboardingUpdate = true;
                }
                // If all approvals are approved, move to Approved state
                else if (approvedCount == totalApprovals && pendingCount == 0)
                {
                    offboardingUpdateDto.OffboardingStatus = OffboardConstants.StateApproved;
                    needsOffboardingUpdate = true;
                }

                // 11. Update offboarding if any changes were made
                if (needsOffboardingUpdate)
                {
                    await _offboardingRepository.UpdateEmployeeOffboardAsync(offboardingUpdateDto);
                }

                return true;
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException($"Validation failed: {ex.Message}", ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException($"Operation failed: {ex.Message}", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception($"Database update failed while submitting approval: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"An unexpected error occurred while submitting approval: {ex.Message}", ex);
            }
        }
    }
}