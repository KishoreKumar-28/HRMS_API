using HRMS_Application.Interfaces.EmployeeOffboarding;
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

        public Task<bool> CreateApprovalAsync(long offboardingId, int approvedBy, string remarks)
        {
            throw new NotImplementedException();
        }
    }
}