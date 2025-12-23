using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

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
            var offboarding = await _offboardingRepository.GetByIdAsync(offboardId) ?? throw new ArgumentException("Invalid Offboarding ID.");

            if (offboarding.OffboardId != 0 && offboarding.OffboardingStatus != OffboardConstants.StateUnderApproval)
            {
                throw new InvalidOperationException($"Cannot submit approval for this offboarding because it is in {offboarding.OffboardingStatus} state.");
            }

            // Check if all Approvals are done
            var offboardApprovals = await _repository.GetAllAsync(offboarding.OffboardId);
            int allApproved = offboardApprovals.Where(a => a.Decision == OffboardConstants.DecisionApproved).Count();

            // If not all approvals are done, just update the current approval
            var offboardApproval = new OffboardApprovalDto
            {
                OffboardId = offboardId,
                ApproverId = approvalRequestDto.ApproverId,
                ApproverRole = OffboardConstants.RoleManager,
                Decision = approvalRequestDto.Decision,
                Feedback = approvalRequestDto.Feedback,
                DecidedAt = DateTime.UtcNow,
                IsActive = true,
                EditedBy = updatedBy,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.UpdateEmployeeApprovalAsync(offboardApproval);

            // 2 Levels of Approval
            if (allApproved > 2)
            {
                // If All approvals are done, update the offboarding status
                var employeeOffboard = new EmployeeOffboardDto
                {
                    OffboardId = offboarding.OffboardId,
                    OffboardingStatus = OffboardConstants.StateApproved,
                    EditedBy = updatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                await _offboardingRepository.UpdateEmployeeOffboardAsync(employeeOffboard);
            }

            return true;
        }
    }
}