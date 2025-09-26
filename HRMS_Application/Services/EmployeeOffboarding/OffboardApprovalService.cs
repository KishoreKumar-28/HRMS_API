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

        public async Task<bool> SubmitApprovalAsync(long offboardingId, int approvedBy, string remarks)
        {
            var offboarding = await _offboardingRepository.GetByIdAsync(offboardingId) ?? throw new ArgumentException("Invalid offboarding ID.");

            if (offboarding.OffboardingStatus == "Approved")
            {
                throw new InvalidOperationException("Offboarding has already been approved.");
            }

            // Check if all Approvals are done
            var allApproved = await _repository.GetAllAsync(offboarding.OffboardId, "Approved");

            if (allApproved != null)
            {
                // If All approvals are done, update the offboarding status and trigger Tasks for Last Week

            }
            else
            {
                // If not all approvals are done, just update the current approval

            }
            var offboardApproval = new OffboardApprovalDto
            {
                OffboardId = offboardingId,
                ApproverId = approvedBy,
                ApproverRole = "Manager", // This should ideally come from the user's role
                Decision = "Approved",
                Remarks = remarks,
                DecidedAt = DateTime.UtcNow,
                IsActive = true,
                CreatedBy = approvedBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.CreateOffboardApprovalAsync(offboardApproval);

            return true;
        }

        public async Task<IEnumerable<OffboardApprovalDto>> GetApprovalsAsync(long? offboardId, string? decision)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<OffboardApprovalDto>> GetApprovalsByOffboardingIdAsync(long offboardingId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> CreateApprovalWorkflowAsync(long offboardingId, int reportingMangerId, int hrId, int createdBy)
        {
            // Check if Offboarding exists
            var offboarding = await _offboardingRepository.GetByIdAsync(offboardingId) ?? new();
            if (offboarding.OffboardingStatus != OffboardingStatesConstants.Initiated)
            {
                throw new InvalidOperationException("Cannot create approval workflow for offboarding that is not Initiated");
            }

            // Check if Approval workflow already exists
            var offboardingApprovals = await _repository.GetAllAsync(offboardingId) ?? [];

            if (offboardingApprovals.Any())
            {
                throw new InvalidOperationException("Approval workflow already exists for this offboarding.");
            }

            // Create Approval for Reporting Manager, HR as per requirement

            var offboardApprovalL1 = new OffboardApprovalDto
            {
                OffboardId = offboardingId,
                ApproverId = reportingMangerId,
                ApproverRole = "Manager",
                Decision = "Pending",
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            var offboardApprovalL2 = new OffboardApprovalDto
            {
                OffboardId = offboardingId,
                ApproverId = hrId,
                ApproverRole = "HR",
                Decision = "Pending",
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.CreateOffboardApprovalAsync(offboardApprovalL1);
            await _repository.CreateOffboardApprovalAsync(offboardApprovalL2);
            return true;
        }
    }
}