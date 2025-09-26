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
            if (offboarding.OffboardingStatus != OffboardConstants.StateInitiated)
            {
                throw new InvalidOperationException("Cannot create approval workflow for offboarding that is not Initiated");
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
                Decision = "Pending",
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            var offboardApprovalL2 = new OffboardApprovalDto
            {
                OffboardId = offboardId,
                ApproverId = hrId,
                ApproverRole = OffboardConstants.RoleHR,
                Decision = "Pending",
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.CreateOffboardApprovalAsync(offboardApprovalL1);
            await _repository.CreateOffboardApprovalAsync(offboardApprovalL2);
            return true;
        }

        public async Task<IEnumerable<OffboardApprovalDto>> GetApprovalsAsync(long? offboardId, int? approvalId = null, int? approverId = null, string? decision = null)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> SubmitApprovalAsync(long offboardId, ApprovalRequestDto approvalRequestDto)
        {
            // This is only for Submitting Approval or Rejection
            var offboarding = await _offboardingRepository.GetByIdAsync(offboardId) ?? throw new ArgumentException("Invalid offboarding ID.");

            if (offboarding.OffboardingStatus == "Approved")
            {
                throw new InvalidOperationException("Offboarding has already been approved.");
            }

            // Check if all Approvals are done
            var allApproved = await _repository.GetAllAsync(offboarding.OffboardId, "Approved");

            if (approvalRequestDto.ApproverRole == OffboardConstants.RoleHR)
            {
                // If All approvals are done, update the offboarding status and trigger Tasks for Last Week

            }
            else
            {
                // If not all approvals are done, just update the current approval
                var offboardApproval = new OffboardApprovalDto
                {
                    OffboardId = approvalRequestDto.OffboardingId,
                    ApproverId = approvalRequestDto.ApprovedBy,
                    ApproverRole = OffboardConstants.RoleManager,
                    Decision = approvalRequestDto.Decision,
                    Remarks = approvalRequestDto.Remarks,
                    DecidedAt = DateTime.UtcNow,
                    IsActive = true,
                    CreatedBy = approvalRequestDto.ApprovedBy,
                    CreatedAt = DateTime.UtcNow
                };
                await _repository.UpdateEmployeeApprovalAsync(offboardApproval);
                return true;
            }
            return false;
        }
    }
}